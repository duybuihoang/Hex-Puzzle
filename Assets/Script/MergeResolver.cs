using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Detects merge conditions between a newly placed stack and its neighbors.
/// Initiates plate-transfer animations via PlateAnimator.
/// Does NOT resolve chain reactions — that is ChainReactionController's job.
/// </summary>
public class MergeResolver : MonoBehaviour
{
    [SerializeField] private HexGrid          _grid;
    [SerializeField] private PlateAnimator    _animator;
    [SerializeField] private ChainReactionController _chainController;

    // ──────────────────────────────────────────────
    // Public entry point
    // ──────────────────────────────────────────────

    /// Call after placing a player stack onto targetCell.
    public void ResolvePlacement(HexCell targetCell)
    {
        if (!targetCell.HasStack) return;
        CheckAndMerge(targetCell, null);
    }

    // ──────────────────────────────────────────────
    // Core merge check
    // ──────────────────────────────────────────────

    /// Check all 6 neighbors of sourceCell for merge conditions.
    /// originCell = the cell that just triggered this check (to avoid ping-pong).
    public void CheckAndMerge(HexCell sourceCell, HexCell originCell)
    {
        if (!sourceCell.HasStack) return;

        PlateColor topColor = sourceCell.CurrentStack.TopColor;
        var neighbors = _grid.GetNeighbors(sourceCell.Coord);

        foreach (var neighbor in neighbors)
        {
            if (neighbor == originCell)    continue;  // don't bounce back
            if (!neighbor.HasStack)        continue;
            if (neighbor.TopColor != topColor) continue;

            // Merge: plates from sourceCell → neighbor
            ExecuteMerge(sourceCell, neighbor);
            return; // one merge per check; ChainController handles subsequent
        }
    }

    // ──────────────────────────────────────────────
    // Merge execution
    // ──────────────────────────────────────────────

    private void ExecuteMerge(HexCell from, HexCell to)
    {
        PlateStack fromStack = from.CurrentStack;
        PlateStack toStack   = to.CurrentStack;

        // Collect plates that will fly (all plates in fromStack)
        var flyingPlates = new List<Plate>(fromStack.Plates);
        int startIndex   = toStack.Count; // where they'll land

        // Detach from source cell immediately (data side)
        from.ClearStack();
        Destroy(fromStack.gameObject, 2f); // clean up after animation

        // Animate plates flying into the target stack
        _animator.AnimatePlatesFlying(
            flyingPlates,
            toStack,
            startIndex,
            onComplete: () =>
            {
                // Physically add plates to target stack
                foreach (var plate in flyingPlates)
                    toStack.AddPlate(plate);

                // Notify chain controller to check for clears + further merges
                _chainController.OnMergeComplete(to);
            }
        );
    }
}
