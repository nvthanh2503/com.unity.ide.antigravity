# Shader Recipes & VFX for Game UI

This document provides shader logic, parameters, and integration guides for high-production game UI visual effects.

---

## 1. Shiny Sweep (Light Streak / Button Glint)

Used on primary Call-To-Action (CTA) buttons ("PLAY", "PURCHASE", "CLAIM") to draw player eyes.

### Shader Logic (HLSL / Unity UI Shader Graph)
The shader calculates an inclined linear gradient travelling across the UV coordinates over time:

```hlsl
// UV coordinate rotation by 45 degrees
float2 rotateUV(float2 uv, float angle) {
    float s = sin(angle);
    float c = cos(angle);
    float2x2 rot = float2x2(c, -s, s, c);
    return mul(uv - 0.5, rot) + 0.5;
}

fixed4 frag(v2f IN) : SV_Target {
    fixed4 col = tex2D(_MainTex, IN.texcoord) * IN.color;

    // Time-based sweep position
    // _SweepWidth: typically 0.15 - 0.25
    // _CycleTime: typically 3.0 seconds
    float cycle = fmod(_Time.y, _CycleTime) / _SweepDuration; // 0 to 1 during sweep, >1 during pause
    
    if (cycle <= 1.0) {
        float2 rotUV = rotateUV(IN.texcoord, 0.785398); // 45 deg
        float sweepPos = lerp(-0.5, 1.5, cycle);
        float dist = abs(rotUV.x - sweepPos);
        float intensity = saturate(1.0 - dist / _SweepWidth);
        
        // Additive sheen
        col.rgb += intensity * _ShineColor.rgb * col.a;
    }

    return col;
}
```

### Tuning Parameters
- **Sweep Duration:** `0.45s - 0.6s` (The streak moves quickly across the button).
- **Rest Interval:** `2.5s - 3.5s` (Do not run continuously; a rest interval prevents visual fatigue).
- **Width:** `15% - 20%` of element width.
- **Color:** White `#FFFFFF` with `intensity: 1.5x` or tint-matched to button hue.

---

## 2. Frosted Glass Backdrop (Background Blur)

Used when modals or dialogs open to blur the active gameplay behind them.

### Integration with `mob-sakai / UIEffect`
In Unity uGUI, attach `UIEffect` or `UIBlur` component to the Backdrop Image:
- **Effect Mode:** `Blur`
- **Blur Factor:** `0.35 - 0.55`
- **Color Tint:** `#000000` with `Alpha: 0.65`

### WebGL / PixiJS Shader Snippet
```typescript
import * as PIXI from 'pixi.js';

export function createFrostedBackdrop(width: number, height: number): PIXI.Container {
    const container = new PIXI.Container();

    // Dark overlay
    const bg = new PIXI.Graphics();
    bg.beginFill(0x000000, 0.65);
    bg.drawRect(0, 0, width, height);
    bg.endFill();
    container.addChild(bg);

    // Optional: attach BlurFilter if GPU budget permits
    const blur = new PIXI.BlurFilter(8);
    container.filters = [blur];

    return container;
}
```

---

## 3. Legendary Sunray / SSR Aura

Used behind high-rarity loot, chest openings, or character summon screens.

### Key Rules
1. **Always use Additive Blending:**
   - In Unity: Material with Blend mode `One One` (Particles/Additive or UI Additive).
   - In PixiJS: `sprite.blendMode = PIXI.BLEND_MODES.ADD;`
2. **Dual-Layer Rotation:**
   - Layer A (Large 12-beam sunray): Rotate clockwise at `15 deg/s`.
   - Layer B (Subtle inner radial glow): Rotate counter-clockwise at `8 deg/s`.
3. **Pulsing Intensity:**
   - Modulate alpha between `0.7` and `1.0` using a sine wave (`frequency: 1.5 Hz`) to give the aura a breathing pulse.

---

## 4. UI Particle Systems (Canvas Sorting & Masking)

To make particles render inside or directly over UI without extra cameras:

### In Unity (using `ParticleEffectForUGUI`):
1. Attach `UIParticle` component to the root of the particle GameObject.
2. Ensure the `Canvas` is in `Screen Space - Camera` or `World Space` (or enable custom sorting order if `Overlay`).
3. Set `Sorting Order` = Canvas Order + 1 (so particles appear in front of frames).
4. If particles must be clipped inside a scroll rect or panel, check **3D Masking / Soft Mask** compatibility.

### Common Particle Emitter Presets for UI:
* **Chest Reward Burst:** 40 particles, burst mode, life $0.8s$, radial spread $360^\circ$, gravity $150$, Additive shimmer texture.
* **Button Sparkle:** 3 particles per tap, life $0.4s$, scale $1.0 \rightarrow 0$, upward drift.
