using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Axial coordinate for hex grid logic.
/// </summary>
[System.Serializable]
public struct AxialCoord
{
    public int Q;
    public int R;

    public AxialCoord(int q, int r) { Q = q; R = r; }

    // The 6 hex neighbor directions in axial space
    public static readonly AxialCoord[] Directions = new AxialCoord[]
    {
        new AxialCoord(+1,  0),
        new AxialCoord(-1,  0),
        new AxialCoord( 0, +1),
        new AxialCoord( 0, -1),
        new AxialCoord(+1, -1),
        new AxialCoord(-1, +1),
    };

    public static AxialCoord operator +(AxialCoord a, AxialCoord b) =>
        new AxialCoord(a.Q + b.Q, a.R + b.R);

    public override bool Equals(object obj) =>
        obj is AxialCoord c && c.Q == Q && c.R == R;

    public override int GetHashCode() => Q * 10007 + R;

    public override string ToString() => $"({Q},{R})";
}

/// <summary>
/// Generates and manages the hex grid. Converts between axial coords and world positions.
/// </summary>
public class HexGrid : MonoBehaviour
{
    [Header("Grid Config")]
    public int GridRadius = 3;           // cells from center (0,0)
    public float HexSize   = 1.0f;       // flat-to-flat radius
    public float PrismHeight = 0.3f;     // visual height of board prism

    [Header("Prefabs")]
    public GameObject HexPrismPrefab;    // the board cell visual
    public HexCell    HexCellPrefab;

    // Lookup by axial coord
    private Dictionary<AxialCoord, HexCell> _cells = new();

    void Awake() => GenerateGrid();

    // ──────────────────────────────────────────────
    // Grid Generation
    // ──────────────────────────────────────────────

    public void GenerateGrid()
    {
        _cells.Clear();

        for (int q = -GridRadius; q <= GridRadius; q++)
        {
            int r1 = Mathf.Max(-GridRadius, -q - GridRadius);
            int r2 = Mathf.Min( GridRadius, -q + GridRadius);
            for (int r = r1; r <= r2; r++)
            {
                CreateCell(new AxialCoord(q, r));
            }
        }
    }

    private void CreateCell(AxialCoord coord)
    {
        Vector3 worldPos = AxialToWorld(coord);

        // Spawn visual prism
        if (HexPrismPrefab != null)
        {
            var prism = Instantiate(HexPrismPrefab, worldPos, Quaternion.identity, transform);
            prism.name = $"Prism_{coord}";
        }

        // Spawn cell logic object
        HexCell cell = HexCellPrefab != null
            ? Instantiate(HexCellPrefab, worldPos, Quaternion.identity, transform)
            : new GameObject($"Cell_{coord}").AddComponent<HexCell>();

        cell.name       = $"Cell_{coord}";
        cell.Coord      = coord;
        cell.WorldPos   = worldPos;
        cell.Grid       = this;

        _cells[coord] = cell;
    }

    // ──────────────────────────────────────────────
    // Coordinate Conversion
    // ──────────────────────────────────────────────

    /// Flat-top hex layout, xz plane
    public Vector3 AxialToWorld(AxialCoord c)
    {
        float x = HexSize * (3f / 2f * c.Q);
        float z = HexSize * (Mathf.Sqrt(3f) / 2f * c.Q + Mathf.Sqrt(3f) * c.R);
        return new Vector3(x, PrismHeight, z);
    }

    // ──────────────────────────────────────────────
    // Lookups
    // ──────────────────────────────────────────────

    public HexCell GetCell(AxialCoord coord) =>
        _cells.TryGetValue(coord, out var cell) ? cell : null;

    public List<HexCell> GetNeighbors(AxialCoord coord)
    {
        var result = new List<HexCell>(6);
        foreach (var dir in AxialCoord.Directions)
        {
            var neighbor = GetCell(coord + dir);
            if (neighbor != null) result.Add(neighbor);
        }
        return result;
    }

    public IEnumerable<HexCell> AllCells => _cells.Values;
}
