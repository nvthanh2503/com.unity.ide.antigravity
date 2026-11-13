# Easing Curves & Juice Physics Reference

This reference provides mathematical formulations, exact duration parameters, and code snippets for juicing up game UI animations.

---

## 1. Quick Parameters Cheat Sheet

| Animation Type | Duration | Easing Function | Overshoot ($\sigma$) | Visual Outcome |
| :--- | :--- | :--- | :--- | :--- |
| **Button PointerDown** | `0.06s - 0.08s` | `Ease.InQuad` | N/A | Quick inward squeeze (`0.92x`) |
| **Button PointerUp** | `0.18s - 0.22s` | `Ease.OutBack` | `1.5 - 1.7` | Bouncy release past `1.0x` then settles |
| **Popup Open (Pop-In)**| `0.28s - 0.32s` | `Ease.OutBack` | `1.4` | Snappy dialog appearance |
| **Popup Close (Dismiss)**| `0.15s - 0.20s` | `Ease.InBack` | `1.2` | Fast zoom-out disappearance |
| **Reward Chest Open** | `0.45s` | `Ease.OutElastic` | `0.8` (Period) | Springy lid pop |
| **HUD Counter Punch** | `0.12s` | `Ease.OutQuad` $\rightarrow$ `InQuad` | N/A | Scale `1.25x` $\rightarrow$ `1.0x` on item receive |
| **Card Draw / Deal** | `0.25s` | `Ease.OutCubic` | N/A | Smooth deceleration onto table |

---

## 2. Mathematical Easing Functions

If implementing directly without an external library (e.g. raw Canvas, WebGL, custom shader):

### OutBack (Snappy & Bouncy)
Useful for buttons, popups, and badges.
```typescript
export function easeOutBack(x: number, overshoot = 1.70158): number {
    const c1 = overshoot;
    const c3 = c1 + 1;
    return 1 + c3 * Math.pow(x - 1, 3) + c1 * Math.pow(x - 1, 2);
}
```

### OutElastic (Wobbly / Jelly Effect)
Useful for jelly icons, stars, and unlock badges.
```typescript
export function easeOutElastic(x: number): number {
    const c4 = (2 * Math.PI) / 3;
    return x === 0
        ? 0
        : x === 1
        ? 1
        : Math.pow(2, -10 * x) * Math.sin((x * 10 - 0.75) * c4) + 1;
}
```

---

## 3. Reward Currency Flight (Parabolic Bezier)

Flying coins, gems, and stars should follow a 3-point Quadratic Bezier path:

$$B(t) = (1 - t)^2 P_0 + 2(1 - t)t P_1 + t^2 P_2 \quad (0 \le t \le 1)$$

* $P_0$: Origin position (e.g., center of screen / chest).
* $P_1$: Control point (random offset upward and outward to create the arc).
* $P_2$: Target HUD anchor (e.g., Coin counter icon in top-left).

### Complete Unity C# DOTween Implementation:
```csharp
using DG.Tweening;
using UnityEngine;

public class CurrencyFlightService : MonoBehaviour
{
    [SerializeField] private GameObject coinPrefab;
    [SerializeField] private RectTransform targetHudIcon;
    [SerializeField] private Transform uiCanvasTransform;

    public void SpawnRewardFlight(Vector3 startWorldPos, int coinCount = 8)
    {
        for (int i = 0; i < coinCount; i++)
        {
            float delay = i * 0.04f;
            GameObject coin = Instantiate(coinPrefab, uiCanvasTransform);
            coin.transform.position = startWorldPos;

            // Compute random control point P1 (scatter arc)
            float scatterX = Random.Range(-150f, 150f);
            float scatterY = Random.Range(100f, 250f);
            Vector3 controlPoint = startWorldPos + new Vector3(scatterX, scatterY, 0f);
            Vector3 targetPos = targetHudIcon.position;

            Vector3[] path = new Vector3[] { startWorldPos, controlPoint, targetPos };

            // Animate along path
            coin.transform.DOPath(path, 0.65f, PathType.CatmullRom)
                .SetDelay(delay)
                .SetEase(Ease.InQuad)
                .OnComplete(() =>
                {
                    // Punch target icon on each arrival
                    targetHudIcon.DOKill();
                    targetHudIcon.localScale = Vector3.one;
                    targetHudIcon.DOPunchScale(new Vector3(0.25f, 0.25f, 0f), 0.12f, 1, 0.5f);

                    Destroy(coin);
                });
        }
    }
}
```

---

## 4. Slot Machine Number Counter (Ticker Roll)

When adding coins (e.g., $1,000 \rightarrow 1,500$), animate the count-up smoothly:

```csharp
public static Sequence AnimateNumberCounter(TMPro.TMP_Text textLabel, int fromVal, int toVal, float duration = 0.5f)
{
    int current = fromVal;
    return DOTween.To(() => current, x => {
        current = x;
        textLabel.text = current.ToString("N0");
    }, toVal, duration).SetEase(Ease.OutCubic);
}
```
