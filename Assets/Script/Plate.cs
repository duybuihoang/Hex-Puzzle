using UnityEngine;

/// <summary>
/// Color identity for plates.
/// Add more colors here; materials are looked up via PlateMaterialRegistry.
/// </summary>
public enum PlateColor
{
    Red,
    Blue,
    Green,
    Yellow,
    Purple,
    Orange
}

/// <summary>
/// A single hexagonal plate — the atomic game element.
/// Thin, coin-like hexagonal mesh with a color identity.
/// </summary>
[RequireComponent(typeof(MeshRenderer))]
public class Plate : MonoBehaviour
{
    [field: SerializeField]
    public PlateColor Color { get; private set; }

    private MeshRenderer _renderer;

    void Awake() => _renderer = GetComponent<MeshRenderer>();

    /// Assign color and apply visual material.
    public void Initialize(PlateColor color, PlateMaterialRegistry registry)
    {
        Color = color;
        if (registry != null)
            _renderer.material = registry.GetMaterial(color);
    }

    /// Stack index used by PlateStack to position this plate.
    public int StackIndex { get; set; }
}
