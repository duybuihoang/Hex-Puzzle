using UnityEngine;

/// <summary>
/// Represents a single hex cell on the board.
/// Holds the axial coordinate, world position, and the current stack (if any).
/// </summary>
public class HexCell : MonoBehaviour
{
    public AxialCoord Coord    { get; set; }
    public Vector3    WorldPos { get; set; }
    public HexGrid    Grid     { get; set; }

    // The stack of plates sitting on this cell (null = empty)
    public PlateStack CurrentStack { get; private set; }

    // Height above the prism top where stacks sit
    [SerializeField] private float _stackBaseOffset = 0.15f;

    /// World position where the base of a stack should sit
    public Vector3 StackBasePosition =>
        WorldPos + Vector3.up * _stackBaseOffset;

    // ──────────────────────────────────────────────
    // Stack Management
    // ──────────────────────────────────────────────

    /// Place a stack on this cell. Positions it correctly.
    public void PlaceStack(PlateStack stack)
    {
        if (CurrentStack != null)
        {
            Debug.LogWarning($"[HexCell] {Coord} already has a stack!");
            return;
        }

        CurrentStack = stack;
        stack.transform.SetParent(transform);
        stack.transform.localPosition = Vector3.up * _stackBaseOffset;
    }

    /// Remove the stack from this cell (e.g., after full merge).
    public void ClearStack()
    {
        if (CurrentStack != null)
        {
            CurrentStack.transform.SetParent(null);
            CurrentStack = null;
        }
    }

    /// Convenience: is this cell occupied?
    public bool HasStack => CurrentStack != null && CurrentStack.Count > 0;

    /// Top color of the current stack (null if empty)
    public PlateColor? TopColor =>
        HasStack ? CurrentStack.TopColor : (PlateColor?)null;
}
