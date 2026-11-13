---
name: game-ui-juice-and-polish
description: >-
  Design, architect, and code AAA-level polished, juicy, and visually stunning game user interfaces.
  Enforces the 5-layer UI hierarchy, squash & stretch button physics, reward flight bezier trajectories,
  UIEffect shaders (shiny sweep, frosted blur, SSR aura), procedural rounded corners, 9-slice vector rules,
  and 3D gradient typography.
---

# Game UI Juice & Polish Skill

This skill instructs the agent on how to architect, style, and code **juicy, tactile, high-production game interfaces** (Unity uGUI/UI Toolkit, PixiJS WebGL2, or HTML/Canvas). It transforms flat, lifeless menus into responsive, bouncy, and visually rich gaming experiences.

---

## 💎 The Core Philosophy: What Makes Game UI "Juicy"?

A functional UI communicates information; a **Juicy Game UI** rewards the player's senses on every interaction.
Whenever designing or coding game UI components, you **MUST** ensure:
1. **Depth over Flatness**: Every modal, frame, and button has physical volume (bevels, 3-stop gradients, drop shadows, highlights).
2. **Tactile Feedback**: No button just changes color; it compresses under touch, bounces back on release, and emits particles/audio cues.
3. **Layer Isolation**: UI elements never blend into the gameplay background. Every modal strictly follows the **5-Layer Architecture**.

---

## 🏛️ 1. The 5-Layer Modal & Popup Architecture

Never render a popup as a single flat rectangle. Every dialog, chest reward, shop item, or level-complete screen **MUST** be structured in 5 discrete, decoupled layers:

```
┌─────────────────────────────────────────────────────────────┐
│ Layer 5: Action Pop-out (Nút chính nhô 20-30% ra khỏi viền) │
├─────────────────────────────────────────────────────────────┤
│ Layer 4: Content Grid   (Item cards, text, rewards, stats)  │
├─────────────────────────────────────────────────────────────┤
│ Layer 3: Ribbon/Header  (Dải ruy băng vắt ngang đỉnh modal)  │
├─────────────────────────────────────────────────────────────┤
│ Layer 2: Beveled Frame  (Khung 9-slice viền nổi 3D, bo góc) │
├─────────────────────────────────────────────────────────────┤
│ Layer 1: Backdrop Dim   (Nền đen 60-70% alpha + Blur mờ)    │
└─────────────────────────────────────────────────────────────┘
```

1. **Layer 1 - Backdrop Dim:**
   - Darkening: Black color with `alpha: 0.65 - 0.75`.
   - Frosted Glass: Apply blur/dof to background game scene so the modal has complete focus.
2. **Layer 2 - Beveled Frame (Khung viền 3D):**
   - 9-Slice border with bright highlight on top-left edge, deep shadow on bottom-right edge.
   - Inner body fill with subtle vertical gradient (slightly lighter at top).
3. **Layer 3 - Ribbon / Header Badge:**
   - The header banner must NOT be inside the frame; it sits on top of the upper border, overlapping it to break the boxy silhouette.
   - Gold or colored ribbon with folded wings behind the main banner.
4. **Layer 4 - Content Grid:**
   - Inner indented panels (sunken effect: dark inner shadow) for item slots.
5. **Layer 5 - Action Pop-out Buttons:**
   - The primary CTA button (e.g. "CLAIM", "PLAY", "BUY") should hang over the bottom edge by 20% to 30%, making it feel physically clickable.

---

## ⚡ 2. Micro-Interactions & "Juice" Physics

For full curve parameters and formulas, consult [references/easing-curves.md](references/easing-curves.md).

### A. Button Press (Squash & Stretch)
- **Pointer Down:**
  - Scale: `(0.92, 0.92)`
  - Duration: `0.06s - 0.08s`
  - Easing: `Ease.InQuad` (dồn nén lực)
  - Color filter: Brightness `-10%`
- **Pointer Up / Click:**
  - Scale overshoot: `(1.06, 1.06)` $\rightarrow$ return to `(1.0, 1.0)`
  - Duration: `0.18s - 0.22s`
  - Easing: `Ease.OutBack` with overshoot amplitude `1.4 - 1.7`
  - Trigger: Particle burst + click sound

### B. Modal Pop-In Animation
- Start state: `Scale (0.5, 0.5)`, `Alpha 0`
- Target state: `Scale (1.0, 1.0)`, `Alpha 1`
- Animation: Scale overshoots to `1.08` at 65% of time, then settles to `1.0` with `Ease.OutBack`.
- Duration: `0.25s - 0.35s` (Never make UI dialogs take $> 0.4s$ to open; it frustrates players).

### C. Parabolic Reward Flight (Coins / Gems / Stars)
- Never fly rewards in a straight line.
- Spawn $5 - 12$ coin instances with a slight scatter delay ($0.03s$ between coins).
- **Trajectory:** 3-point Quadratic Bezier:
  1. $P_0$: Chest / reward anchor.
  2. $P_1$: Peak arc point (scatter outward and upward with random angle).
  3. $P_2$: Target HUD icon (top-left / top-right).
- **HUD Impact:** When each coin lands, punch-scale the HUD counter (`scale: 1.25 -> 1.0` in $0.1s$) and tick the counter up.

### D. Number Counter Roll
- Ticker animation: Interpolate numbers from `current` to `target` using `Ease.OutCubic` over $0.4s - 0.8s$.

---

## ✨ 3. Shaders & Visual Effects (VFX)

For full HLSL/GLSL code and component recipes, consult [references/shader-recipes.md](references/shader-recipes.md).

1. **Shiny Sweep (Light Sweep):**
   - A diagonal $45^\circ$ white streak of light sweeping across VIP buttons or special badges.
   - Cycle: Sweep duration $0.5s$, pause $2.5s - 3.5s$ before repeating.
2. **Legendary / SSR Sunray Aura:**
   - Rotating sunray texture behind high-rarity cards or chest rewards.
   - Blending: **Additive Blending** (`BLEND_MODES.ADD`).
   - Rotation: Constant `12 - 18 deg/sec`.
3. **UI Particle Integration:**
   - Always verify Canvas sorting order. UI particles must render between Layer 4 and Layer 5 (or on top of Layer 5 for reward bursts).
4. **Grayscale / Locked States:**
   - Do NOT just set opacity to 50%.
   - Apply a desaturation shader (Grayscale 100%) and lower contrast/brightness by 20% to clearly signal an inactive state.

---

## 🎨 4. 3D Typography, Gradient Styling & Zero Text Sprite Export Rule (TextMeshPro Native)

For exact hex tokens and styles, consult [references/color-tokens.md](references/color-tokens.md).

### 🚫 Mandatory Rule: DO NOT Export Static Text Sprites (`Text_*.png`)
- **NEVER slice, export, or store static `Text/` folders or `Text_*.png` image files** when preparing UI assets for Unity (`TextMeshProUGUI`) or WebGL2/PixiJS dynamic text systems.
- **Why:** Static text sprites break localization, scale poorly across resolutions, bloat texture atlases, and prevent dynamic number ticker animations (coins, timers, stages, prices, multipliers).
- **What to Export Instead:**
  1. **100% Textless Blank Bases (`BG/Base_*_Blank.png`, `Buttons/Base_*_Blank.png`)**: Every button, ribbon, header banner, pill counter, progress bar, badge, and card MUST have all text completely removed/inpainted so its surface is 100% blank and ready for `TextMeshProUGUI` overlay.
  2. **Standalone 3D Icons (`Icons/Icon_*.png`)**: Decouple all icons from text labels (e.g., separate `+500 COINS` or `x50` from the coin/chest icon, discard the text sprite, and export only the clean standalone icon).

### Casual / Mid-Core Game Text Formula (Rendered via Unity TextMeshPro / SDF Shader):
1. **Vertical 3-Stop Gradient:**
   - Top 15%: Highlight (Extra bright tint).
   - Middle: True Base Color (Vibrant, high saturation).
   - Bottom 20%: Dark Shadow (Rich dark shade of base hue).
2. **Thick Outline (Stroke):**
   - Solid dark or black stroke ($3\text{px} - 6\text{px}$ depending on screen resolution).
3. **Directional Hard Shadow:**
   - $45^\circ$ down-right or pure downward offset ($4\text{px} - 8\text{px}$).
   - Solid color with $100\%$ alpha (comic/casual style) or $60\%$ blur (tactical style).

---

## 🛠️ 5. Implementation Quick Reference

### Unity (C# + DOTween)
```csharp
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class JuicyButton : MonoBehaviour
{
    [SerializeField] private RectTransform targetTransform;
    private Vector3 originalScale;

    private void Awake() => originalScale = targetTransform.localScale;

    public void OnPointerDown()
    {
        targetTransform.DOKill();
        targetTransform.DOScale(originalScale * 0.92f, 0.08f).SetEase(Ease.OutQuad);
    }

    public void OnPointerUp()
    {
        targetTransform.DOKill();
        targetTransform.DOScale(originalScale, 0.2f).SetEase(Ease.OutBack);
    }
}
```

### PixiJS v7 (WebGL2 / TypeScript)
```typescript
import * as PIXI from 'pixi.js';

export function createJuicyButton(texture: PIXI.Texture, onClick: () => void): PIXI.Container {
    const container = new PIXI.Container();
    const sprite = new PIXI.Sprite(texture);
    sprite.anchor.set(0.5);
    container.addChild(sprite);
    container.eventMode = 'static';
    container.cursor = 'pointer';

    container.on('pointerdown', () => {
        container.scale.set(0.92);
    });

    container.on('pointerup', () => {
        // Elastic / Back bounce
        let t = 0;
        const start = 0.92;
        const animate = () => {
            t += 0.08;
            // OutBack formula
            const c1 = 1.70158;
            const c3 = c1 + 1;
            const progress = Math.min(1, t);
            const scale = 1 + c3 * Math.pow(progress - 1, 3) + c1 * Math.pow(progress - 1, 2);
            container.scale.set(start + (1 - start) * scale);
            if (progress < 1) requestAnimationFrame(animate);
            else onClick();
        };
        requestAnimationFrame(animate);
    });

    return container;
}
```

---

## 📋 Quality Verification Checklist

Before considering any game UI task complete, verify:
- [ ] Is there clear visual hierarchy (5-layer architecture)?
- [ ] Do all interactive buttons have squash & stretch touch feedback?
- [ ] Are dialog open/close animations snappier than 0.35s?
- [ ] Is text readable over noisy gameplay backgrounds (3-stop gradient + stroke + shadow)?
- [ ] Do high-tier items or CTA buttons have active shader effects (Shiny sweep or Additive sunray)?
- [ ] Are safe areas respected (avoiding notch and bottom bar home indicators)?
