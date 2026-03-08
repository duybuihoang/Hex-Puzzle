using System.Collections.Generic;
using UnityEngine;

// ══════════════════════════════════════════════════════════
// PlateMaterialRegistry
// Centralises material lookup so Plate doesn't need direct
// references to every material asset.
// ══════════════════════════════════════════════════════════

[CreateAssetMenu(menuName = "HexPuzzle/PlateMaterialRegistry")]
public class PlateMaterialRegistry : ScriptableObject
{
    [System.Serializable]
    public struct ColorMaterialPair
    {
        public PlateColor Color;
        public Material   Material;
    }

    [SerializeField] private List<ColorMaterialPair> _entries = new();

    private Dictionary<PlateColor, Material> _lookup;

    private void OnEnable()
    {
        _lookup = new Dictionary<PlateColor, Material>();
        foreach (var entry in _entries)
            _lookup[entry.Color] = entry.Material;
    }

    public Material GetMaterial(PlateColor color)
    {
        if (_lookup == null) OnEnable();
        return _lookup.TryGetValue(color, out var mat) ? mat : null;
    }
}


// ══════════════════════════════════════════════════════════
// HexMeshGenerator
// Procedurally builds a flat-top hexagonal prism mesh.
// Attach to an empty GameObject; call Generate() at runtime
// or use [ContextMenu] to bake in the editor.
// ══════════════════════════════════════════════════════════

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class HexMeshGenerator : MonoBehaviour
{
    [SerializeField] private float _radius = 0.95f;  // slightly < 1 for visual gap
    [SerializeField] private float _height = 0.3f;

    [ContextMenu("Generate Hex Prism Mesh")]
    public void Generate()
    {
        GetComponent<MeshFilter>().mesh = BuildHexPrism(_radius, _height);
    }

    void Awake() => Generate();

    public static Mesh BuildHexPrism(float radius, float height)
    {
        var mesh = new Mesh { name = "HexPrism" };

        // 6 top + 6 bottom = 12 ring verts + 2 center verts
        var verts   = new List<Vector3>();
        var tris    = new List<int>();
        var normals = new List<Vector3>();
        var uvs     = new List<Vector2>();

        // Center top / bottom
        verts.Add(new Vector3(0, height, 0));   // 0: top center
        verts.Add(new Vector3(0, 0,      0));   // 1: bot center
        normals.Add(Vector3.up);
        normals.Add(Vector3.down);
        uvs.Add(new Vector2(0.5f, 0.5f));
        uvs.Add(new Vector2(0.5f, 0.5f));

        for (int i = 0; i < 6; i++)
        {
            float angle = Mathf.Deg2Rad * (60f * i);   // flat-top
            float x = radius * Mathf.Cos(angle);
            float z = radius * Mathf.Sin(angle);

            verts.Add(new Vector3(x, height, z));  // top ring  2..7
            verts.Add(new Vector3(x, 0,      z));  // bot ring  8..13
            normals.Add(Vector3.up);
            normals.Add(Vector3.down);
            uvs.Add(new Vector2(x / radius * 0.5f + 0.5f, z / radius * 0.5f + 0.5f));
            uvs.Add(new Vector2(x / radius * 0.5f + 0.5f, z / radius * 0.5f + 0.5f));
        }

        // Top face (fan from center)
        for (int i = 0; i < 6; i++)
        {
            int cur  = 2 + i * 2;
            int next = 2 + ((i + 1) % 6) * 2;
            tris.AddRange(new[] { 0, next, cur });
        }

        // Bottom face (fan, reversed winding)
        for (int i = 0; i < 6; i++)
        {
            int cur  = 3 + i * 2;
            int next = 3 + ((i + 1) % 6) * 2;
            tris.AddRange(new[] { 1, cur, next });
        }

        // Side quads
        for (int i = 0; i < 6; i++)
        {
            int tCur  = 2 + i * 2;
            int tNext = 2 + ((i + 1) % 6) * 2;
            int bCur  = tCur  + 1;
            int bNext = tNext + 1;

            tris.AddRange(new[] { tCur, tNext, bNext });
            tris.AddRange(new[] { tCur, bNext, bCur  });
        }

        mesh.SetVertices(verts);
        mesh.SetTriangles(tris, 0);
        mesh.SetNormals(normals);
        mesh.SetUVs(0, uvs);
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        return mesh;
    }
}


// ══════════════════════════════════════════════════════════
// StackFactory
// Creates PlateStack GameObjects at runtime.
// ══════════════════════════════════════════════════════════

public static class StackFactory
{
    /// Build a random player stack with the given plate count and color set.
    public static PlateStack CreateRandomStack(
        int              plateCount,
        PlateColor[]     availableColors,
        GameObject       platePrefab,
        PlateStack       stackPrefab,
        PlateMaterialRegistry registry,
        Transform        parent = null)
    {
        var stackGO = Object.Instantiate(stackPrefab, parent);
        stackGO.name = "PlayerStack";

        for (int i = 0; i < plateCount; i++)
        {
            var color     = availableColors[Random.Range(0, availableColors.Length)];
            var plateGO   = Object.Instantiate(platePrefab, stackGO.transform);
            var plate     = plateGO.GetComponent<Plate>();
            plate.Initialize(color, registry);
            stackGO.AddPlate(plate);
        }

        return stackGO;
    }
}
