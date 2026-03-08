# HexPuzzle — Unity Architecture

## Overview

A 3D hexagonal stacking puzzle where the player places colored plate-stacks onto a hex-prism board.
Matching top colors trigger merge animations, cascading chain reactions, and color-clear bursts.

---

## File Structure

```
HexPuzzle/
├── HexGrid.cs                  # Grid generation + axial↔world conversion
├── HexCell.cs                  # Per-cell data: coord, stack slot, neighbors
├── Plate.cs                    # Single colored plate (MonoBehaviour)
├── PlateStack.cs               # Vertical pile of plates
├── MergeResolver.cs            # Detects & executes neighbor merges
├── ChainReactionController.cs  # Recursive clear + chain merge driver
├── PlateAnimator.cs            # DOTween fly / clear / bounce animations
├── BoardManager.cs             # Input → placement → system orchestration
└── Utilities.cs                # PlateMaterialRegistry, HexMeshGenerator, StackFactory
```

---

## Dependencies

| Package | Source |
|---------|--------|
| **DOTween** (Free or Pro) | Unity Asset Store |

---

## Scene Setup

### 1. Create Manager GameObject
- Add `HexGrid`, `BoardManager`, `MergeResolver`, `ChainReactionController`, `PlateAnimator`

### 2. HexGrid Settings
| Field | Value |
|-------|-------|
| Grid Radius | 3–5 |
| Hex Size | 1.0 |
| Prism Height | 0.3 |
| Hex Prism Prefab | Prefab with `HexMeshGenerator` + `MeshCollider` on layer `Cell` |
| Hex Cell Prefab | Prefab with `HexCell` component |

### 3. PlateMaterialRegistry (ScriptableObject)
- Right-click Assets → `HexPuzzle/PlateMaterialRegistry`
- Assign one `Material` per `PlateColor` enum value

### 4. Wire references in inspector
```
BoardManager
  ├── _grid            → HexGrid
  ├── _mergeResolver   → MergeResolver
  ├── _chainController → ChainReactionController
  ├── _animator        → PlateAnimator
  └── _materialRegistry → PlateMaterialRegistry SO

MergeResolver
  ├── _grid            → HexGrid
  ├── _animator        → PlateAnimator
  └── _chainController → ChainReactionController

ChainReactionController
  ├── _grid            → HexGrid
  ├── _mergeResolver   → MergeResolver
  └── _animator        → PlateAnimator
```

---

## System Flow

```
Player click
    │
    ▼
BoardManager.PlacePlayerStack(cell)
    │  snap + bounce animation
    ▼
MergeResolver.ResolvePlacement(cell)
    │  scan 6 neighbors
    │  find TopColor match
    ▼
MergeResolver.ExecuteMerge(from → to)
    │  plates fly via PlateAnimator.AnimatePlatesFlying()
    ▼
ChainReactionController.OnMergeComplete(cell)
    │
    ├─ FindClearablePlates()  ←  ≥10 same-color on top?
    │     │ yes → AnimateClear → RemovePlates → ClearStack
    │
    └─ CheckAndMerge(neighbors) → loop back to MergeResolver
         (chain reaction until no more matches)
```

---

## Key Design Decisions

### Axial Coordinates
Hex grids use axial (q, r) coords instead of offset grids. This makes neighbor lookup O(1) and eliminates even/odd row special-casing.

### DOTween `DOJump`
`DOJump(targetPos, jumpPower, numJumps, duration)` produces a natural arc animation without manual Bezier math. Plates are staggered by `_flyStagger` seconds for a cascade effect.

### Coroutine-based chain resolution
`ChainReactionController` uses Unity coroutines + `WaitUntil` to sequence async animations before checking for the next reaction. This avoids race conditions without callback hell.

### Clear Condition
Only a contiguous top-color run of ≥ 10 plates clears. Mixed stacks only clear from the top downward, leaving lower plates intact.

---

## Extending the Game

| Feature | Where to add |
|---------|-------------|
| Score system | `ChainReactionController.ExecuteClear()` |
| Special plates (wild, bomb) | `Plate.cs` — add `PlateType` enum |
| Stack preview UI | `BoardManager.OnPlayerStackConsumed()` |
| Board obstacles | `HexCell.IsBlocked` flag, check in `MergeResolver` |
| Win/lose conditions | `BoardManager`, check after every placement |
| Save/load | Serialize `HexGrid` cell states to JSON |

---

## Clear Threshold
Change `ClearThreshold` in `ChainReactionController.cs`:
```csharp
private const int ClearThreshold = 10;
```
