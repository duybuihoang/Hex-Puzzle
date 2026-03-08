using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Drives the full chain reaction after a merge completes:
///   1. Check for color-clears (10 same-color plates)
///   2. After clearing, re-check neighbors for new merges
///   3. Repeat until no more reactions
/// </summary>
public class ChainReactionController : MonoBehaviour
{
    [SerializeField] private HexGrid       _grid;
    [SerializeField] private MergeResolver _mergeResolver;
    [SerializeField] private PlateAnimator _animator;

    private const int ClearThreshold = 10;

    // ──────────────────────────────────────────────
    // Entry point called by MergeResolver
    // ──────────────────────────────────────────────

    public void OnMergeComplete(HexCell cell)
    {
        StartCoroutine(ResolveChain(cell));
    }

    // ──────────────────────────────────────────────
    // Chain resolution coroutine
    // ──────────────────────────────────────────────

    private IEnumerator ResolveChain(HexCell cell)
    {
        // Step 1: Check for clears on this stack
        bool cleared = false;
        if (cell.HasStack)
        {
            var clearList = FindClearablePlates(cell.CurrentStack);
            if (clearList.Count > 0)
            {
                cleared = true;
                yield return StartCoroutine(ExecuteClear(cell, clearList));
            }
        }

        // Step 2: After clear (or not), check neighbors for new merges
        if (cell.HasStack)
        {
            _mergeResolver.CheckAndMerge(cell, null);
        }

        // Step 3: If we cleared, also check all neighbors (new tops revealed)
        if (cleared)
        {
            foreach (var neighbor in _grid.GetNeighbors(cell.Coord))
            {
                if (neighbor.HasStack)
                    _mergeResolver.CheckAndMerge(neighbor, cell);
            }
        }
    }

    // ──────────────────────────────────────────────
    // Clear detection
    // ──────────────────────────────────────────────

    /// Returns plates to remove if there are >= ClearThreshold of the same color
    /// starting from the top of the stack.
    private List<Plate> FindClearablePlates(PlateStack stack)
    {
        if (stack.Count < ClearThreshold) return new List<Plate>();

        PlateColor topColor = stack.TopColor;
        var matching = new List<Plate>();

        // Walk from top downward
        for (int i = stack.Count - 1; i >= 0; i--)
        {
            if (stack.Plates[i].Color == topColor)
                matching.Add(stack.Plates[i]);
            else
                break; // contiguous top-color run only
        }

        return matching.Count >= ClearThreshold ? matching : new List<Plate>();
    }

    // ──────────────────────────────────────────────
    // Clear execution
    // ──────────────────────────────────────────────

    private IEnumerator ExecuteClear(HexCell cell, List<Plate> plates)
    {
        bool done = false;

        _animator.AnimateClear(plates, onComplete: () =>
        {
            cell.CurrentStack.RemovePlates(plates);
            foreach (var p in plates) Destroy(p.gameObject);

            if (cell.CurrentStack.IsEmpty)
                cell.ClearStack();

            done = true;
        });

        yield return new WaitUntil(() => done);
    }
}
