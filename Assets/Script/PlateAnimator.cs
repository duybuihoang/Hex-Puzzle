using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

/// <summary>
/// All plate animations: flying merge arcs, stacking snaps, clear bursts.
/// Requires DOTween (Demigiant) — import from Unity Asset Store.
/// </summary>
public class PlateAnimator : MonoBehaviour
{
    [Header("Fly Settings")]
    [SerializeField] private float _flyDuration     = 0.35f;
    [SerializeField] private float _flyJumpPower    = 1.5f;
    [SerializeField] private float _flyStagger      = 0.05f;  // delay between each plate

    [Header("Clear Settings")]
    [SerializeField] private float _clearScaleDuration = 0.25f;
    [SerializeField] private float _clearStagger        = 0.04f;

    [Header("Place Settings")]
    [SerializeField] private float _placeBounceStrength = 0.12f;
    [SerializeField] private float _placeDuration       = 0.18f;

    // ──────────────────────────────────────────────
    // Fly animation (merge)
    // ──────────────────────────────────────────────

    /// Animate a list of plates flying to their new positions in targetStack.
    /// startIndex = index in targetStack where first plate will land.
    /// onComplete fires after ALL plates have landed.
    public void AnimatePlatesFlying(
        List<Plate> plates,
        PlateStack  targetStack,
        int         startIndex,
        Action      onComplete)
    {
        int total = plates.Count;
        int done  = 0;

        for (int i = 0; i < total; i++)
        {
            var plate      = plates[i];
            int landIndex  = startIndex + i;
            var landPos    = targetStack.WorldPositionForIndex(landIndex);
            float delay    = i * _flyStagger;

            // Unparent so we can animate in world space
            plate.transform.SetParent(null);

            plate.transform
                .DOJump(landPos, _flyJumpPower, 1, _flyDuration)
                .SetDelay(delay)
                .SetEase(Ease.OutQuad)
                .OnComplete(() =>
                {
                    done++;
                    if (done == total) onComplete?.Invoke();
                });
        }
    }

    // ──────────────────────────────────────────────
    // Clear animation (burst / scale down)
    // ──────────────────────────────────────────────

    /// Animate plates scaling to zero (burst effect) then call onComplete.
    public void AnimateClear(List<Plate> plates, Action onComplete)
    {
        int total = plates.Count;
        int done  = 0;

        for (int i = 0; i < total; i++)
        {
            var plate = plates[i];
            float delay = i * _clearStagger;

            Sequence seq = DOTween.Sequence();
            seq.AppendInterval(delay);

            // Pop up slightly, then shrink away
            seq.Append(plate.transform
                .DOScale(Vector3.one * 1.3f, _clearScaleDuration * 0.4f)
                .SetEase(Ease.OutBack));

            seq.Append(plate.transform
                .DOScale(Vector3.zero, _clearScaleDuration * 0.6f)
                .SetEase(Ease.InBack));

            seq.OnComplete(() =>
            {
                done++;
                if (done == total) onComplete?.Invoke();
            });
        }
    }

    // ──────────────────────────────────────────────
    // Place animation (stack snap + squish bounce)
    // ──────────────────────────────────────────────

    /// Quick squish-and-settle for plates landing on the board.
    public void AnimatePlaceBounce(PlateStack stack)
    {
        foreach (var plate in stack.Plates)
        {
            plate.transform
                .DOPunchScale(
                    Vector3.up * _placeBounceStrength,
                    _placeDuration,
                    vibrato: 5,
                    elasticity: 0.5f)
                .SetDelay(plate.StackIndex * 0.025f);
        }
    }
}
