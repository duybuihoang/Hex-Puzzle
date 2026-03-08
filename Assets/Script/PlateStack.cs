using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// A vertical pile of Plate objects.
/// Handles positioning plates on the Y axis.
/// </summary>
public class PlateStack : MonoBehaviour
{
    [Header("Stacking Config")]
    [SerializeField] private float _plateHeight = 0.06f;  // height of one plate

    private readonly List<Plate> _plates = new();

    // ──────────────────────────────────────────────
    // Properties
    // ──────────────────────────────────────────────

    public int        Count    => _plates.Count;
    public bool       IsEmpty  => _plates.Count == 0;

    public Plate      TopPlate => _plates.Count > 0 ? _plates[^1]  : null;
    public PlateColor TopColor => _plates[^1].Color;

    /// Read-only view of all plates (bottom → top).
    public IReadOnlyList<Plate> Plates => _plates;

    public float PlateHeight => _plateHeight;

    // ──────────────────────────────────────────────
    // Mutation
    // ──────────────────────────────────────────────

    /// Add a plate to the top of this stack.
    public void AddPlate(Plate plate)
    {
        plate.transform.SetParent(transform);
        plate.StackIndex = _plates.Count;
        _plates.Add(plate);
        SetPlateLocalY(plate);
    }

    /// Remove the top plate (returns it; caller must handle it).
    public Plate PopTopPlate()
    {
        if (IsEmpty) return null;
        var plate = _plates[^1];
        _plates.RemoveAt(_plates.Count - 1);
        plate.transform.SetParent(null);
        return plate;
    }

    /// Remove a specific plate by reference.
    public void RemovePlate(Plate plate)
    {
        if (_plates.Remove(plate))
        {
            plate.transform.SetParent(null);
            RebuildPositions();
        }
    }

    /// Remove multiple plates (e.g., a color-clear burst).
    public void RemovePlates(List<Plate> toRemove)
    {
        foreach (var p in toRemove)
        {
            _plates.Remove(p);
            p.transform.SetParent(null);
        }
        RebuildPositions();
    }

    /// Take all plates from another stack and add them on top of this one.
    public void AbsorbStack(PlateStack other)
    {
        // We iterate bottom-to-top so order is preserved
        var incoming = new List<Plate>(other.Plates);
        other._plates.Clear(); // detach data; animations have already moved transforms

        foreach (var plate in incoming)
            AddPlate(plate);
    }

    // ──────────────────────────────────────────────
    // Positioning helpers
    // ──────────────────────────────────────────────

    /// Recalculate local Y for all plates after removal.
    public void RebuildPositions()
    {
        for (int i = 0; i < _plates.Count; i++)
        {
            _plates[i].StackIndex = i;
            SetPlateLocalY(_plates[i]);
        }
    }

    /// Target world position for plate at a given stack index on this stack.
    public Vector3 WorldPositionForIndex(int index) =>
        transform.position + Vector3.up * (_plateHeight * index);

    private void SetPlateLocalY(Plate plate)
    {
        var lp = plate.transform.localPosition;
        lp.y = _plateHeight * plate.StackIndex;
        plate.transform.localPosition = lp;
    }
}
