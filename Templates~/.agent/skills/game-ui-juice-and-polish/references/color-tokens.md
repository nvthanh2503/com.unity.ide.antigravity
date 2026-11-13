# Color Tokens, Typography & Frame Styling Reference

This reference provides exact hex color values, gradient stops, stroke dimensions, and shadow offsets for producing AAA game UI assets.

---

## 1. 3-Stop Gradient Color Palettes

Every game UI button, header ribbon, and currency tag should use a 3-stop vertical gradient (Top Highlight $\rightarrow$ Mid Base $\rightarrow$ Bottom Shadow):

```
┌──────────────────────────────────────────────┐
│ [Stop 0%  - 15%] Highlight (Sáng chói đỉnh)  │
│ [Stop 40% - 60%] Base Color (Màu gốc tươi)  │
│ [Stop 85% - 100%] Shadow (Đáy đậm tạo khối)  │
└──────────────────────────────────────────────┘
```

| Theme | Stop 0% (Highlight) | Stop 50% (Base) | Stop 100% (Shadow) | Best For |
| :--- | :--- | :--- | :--- | :--- |
| **Royal Gold** | `#FFF6A3` | `#FFAE00` | `#CC6800` | Coins, VIP, Primary Claim buttons |
| **Ruby Red** | `#FFA3B2` | `#FF2A4B` | `#990017` | Close buttons, Defeat, Danger, Hearts |
| **Emerald Green**| `#B2FF9E` | `#2BD942` | `#0E731F` | Play buttons, Confirm, Energy, Buy |
| **Sapphire Blue**| `#A3E7FF` | `#0099FF` | `#004F99` | Info buttons, Shield, Mana, Social |
| **Amethyst Violet**| `#E2A3FF` | `#9D2BFF` | `#520099` | Magic, Rare/SSR Cards, Level Up |
| **Dark Obsidian**| `#4A4D59` | `#23252E` | `#13141A` | Modal frames, Background panels |

---

## 2. 3D Beveled Typography Recipes

To make UI text pop off cluttered backgrounds:

### Casual / Cartoon / Mid-Core Style (Brawl Stars, Clash, Royal Match)
* **Font Family:** Heavy, rounded sans-serif or comic display font (e.g., Lilita One, Fredoka One, Titan One, Montserrat ExtraBold).
* **Face Fill:** 3-Stop Gradient (e.g. Royal Gold).
* **Outer Stroke (Outline):**
  * Color: `#1C1306` (for gold) or `#101114` (neutral dark).
  * Width: $3\text{px} - 6\text{px}$ (Proportional to font size, approx $6\% - 8\%$ of font height).
* **Drop Shadow (3D Extrusion):**
  * Direction: $45^\circ$ or $90^\circ$ downward.
  * Distance: $4\text{px} - 8\text{px}$.
  * Alpha: $100\%$ (Hard, crisp edge — never soft blurred).
  * Color: Deepest dark tone matching stroke `#000000`.

---

## 3. 9-Slice Beveled Frame Specifications

When slicing or assembling 9-slice frame sprites:

```
┌──────┬──────────────────────┬──────┐
│ TL   │ Top Highlight Border │ TR   │
├──────┼──────────────────────┼──────┤
│ L    │                      │ R    │
│      │ Center Fill Area     │      │
│      │                      │      │
├──────┼──────────────────────┼──────┤
│ BL   │ Bottom Shadow Border │ BR   │
└──────┴──────────────────────┴──────┘
```

* **Highlight Border (Top & Left):** $2\text{px} - 4\text{px}$ inset line with brightness $+30\%$.
* **Shadow Border (Bottom & Right):** $3\text{px} - 6\text{px}$ inset line with brightness $-40\%$ to simulate a cast shadow from the bevel.
* **Corner Radius:**
  * Small Badges / Tooltips: $8\text{px} - 12\text{px}$
  * Action Buttons: $16\text{px} - 24\text{px}$
  * Main Dialog Frames: $28\text{px} - 40\text{px}$

---

## 4. Mobile Ergonomics & Safe Areas

* **Minimum Touch Target:** $48\text{dp} \times 48\text{dp}$ ($96\text{px} \times 96\text{px}$ on standard 2x retina display).
* **Button Spacing:** Minimum $8\text{dp}$ padding between adjacent interactive elements to prevent mis-clicks.
* **Safe Area Margins:**
  * Top (Notch / Dynamic Island): Keep UI headers at least $44\text{dp} - 54\text{dp}$ below top edge.
  * Bottom (Home Bar / Gesture Navigation): Keep action buttons at least $34\text{dp}$ above screen bottom.
