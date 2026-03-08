using UnityEngine;

/// <summary>
/// Top-level orchestrator for the game board.
/// Handles player input → cell selection → stack placement.
/// Wires MergeResolver, ChainReactionController, and PlateAnimator.
/// </summary>
public class BoardManager : MonoBehaviour
{
    [Header("Systems")]
    [SerializeField] private HexGrid                 _grid;
    [SerializeField] private MergeResolver           _mergeResolver;
    [SerializeField] private ChainReactionController _chainController;
    [SerializeField] private PlateAnimator           _animator;
    [SerializeField] private PlateMaterialRegistry   _materialRegistry;

    [Header("Player Stack")]
    [SerializeField] private PlateStack PlayerStack; // assign in inspector / spawn at runtime

    [Header("Input")]
    [SerializeField] private Camera _camera;
    [SerializeField] private LayerMask _cellLayer;

    // ──────────────────────────────────────────────
    // Unity lifecycle
    // ──────────────────────────────────────────────

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
            HandleClick();
    }

    // ──────────────────────────────────────────────
    // Input handling
    // ──────────────────────────────────────────────

    private void HandleClick()
    {
        if (PlayerStack == null || PlayerStack.IsEmpty) return;

        Ray ray = _camera.ScreenPointToRay(Input.mousePosition);
        if (!Physics.Raycast(ray, out RaycastHit hit, 100f, _cellLayer)) return;

        var cell = hit.collider.GetComponentInParent<HexCell>();
        if (cell == null) return;

        PlacePlayerStack(cell);
    }

    // ──────────────────────────────────────────────
    // Placement
    // ──────────────────────────────────────────────

    public void PlacePlayerStack(HexCell targetCell)
    {
        if (targetCell.HasStack)
        {
            Debug.Log("[BoardManager] Cell already occupied.");
            return;
        }

        // Snap stack to cell
        targetCell.PlaceStack(PlayerStack);

        // Bounce animation for satisfying placement feel
        _animator.AnimatePlaceBounce(PlayerStack);

        // Begin merge resolution
        _mergeResolver.ResolvePlacement(targetCell);

        // Request new player stack (hook into your spawn/queue system)
        PlayerStack = null;
        OnPlayerStackConsumed();
    }

    // ──────────────────────────────────────────────
    // Overridable hooks
    // ──────────────────────────────────────────────

    /// Override or extend to spawn the next player stack from a queue.
    protected virtual void OnPlayerStackConsumed()
    {
        Debug.Log("[BoardManager] Player stack placed. Spawn next stack here.");
        // Example: PlayerStack = StackSpawner.GetNextStack();
    }
}
