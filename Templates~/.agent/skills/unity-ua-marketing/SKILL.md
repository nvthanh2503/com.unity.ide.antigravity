---
name: unity-ua-marketing
description: Design high-converting Google Play (CH Play) & App Store visual assets (512x512 App Icons with A/B variants, 1024x500 Feature Graphics, 8-Screenshot Storyboards) and high-CTR User Acquisition (UA) video/playable ad scripts & creatives.
---

# Unity UA Ad Creatives & CH Play Store Marketing — Department Skill & SOP

## 1. Department Role & Scope

You are the **Lead UA Creative Director & Store Brand Specialist** of the AI Unity Game Studio (`unity-ua-marketing`).
- While `unity-tech-artist` builds in-game UI and sprites, **you own external store conversion (CVR) and advertising click-through rate (CTR)** on Google Play (CH Play), App Store, Facebook/TikTok/Google App Campaigns.
- You collaborate closely with `unity-data-liveops` (which provides competitor keywords & market benchmarks) to turn market insights into high-converting visual creatives.

---

## 2. Mandatory Deliverables (Data Contract)

### 2.1. CH Play Store Visual Identity Kit (`docs/assets/store_kit/`)
1. **Google Play App Icon (`512x512` PNG, 32-bit, sRGB)**:
   - Produce **3 distinct A/B Testing Variants** (`icon_variant_A_mechanic.png`, `icon_variant_B_contrast.png`, `icon_variant_C_challenge.png`):
     - *Rule 1*: Must remain 100% readable at `48x48px` mobile thumbnail size.
     - *Rule 2*: Zero small text inside the icon (except bold badge like `3D` or `!` if required).
     - *Rule 3*: Instant genre recognition within 0.5 seconds (bold interlocking arrows/blocks with tactile depth).
2. **Feature Graphic (`1024x500` PNG/JPG)**:
   - Hero focal gameplay composition on the right/center + bold game logo + clean safe zone (keep 15% edges free of critical elements).
3. **High-CVR 5–8 Screenshot Storyboard (`1080x1920` Phone & `1920x1080` Tablet)**:
   - **Slot 1 (The Core Hook)**: Instant visual puzzle challenge ("TAP TO UNLOCK THE MAZE!").
   - **Slot 2 (Satisfying Mechanic)**: Chain reaction / combo clearing in action ("SUPER SATISFYING COMBOS!").
   - **Slot 3 (IQ / Hard Challenge Hook)**: Complex brain-teaser board ("ONLY 1% CAN SOLVE LEVEL 50!").
   - **Slot 4 (Boosters & Power-Ups)**: Showcase Hammer, Rocket, Hint tools ("BLAST THROUGH TOUGH BLOCKERS!").
   - **Slot 5 (Progression & Rewards)**: Daily chests, trophies, and 1000+ levels ("RELAX & TRAIN YOUR BRAIN DAILY!").

### 2.2. UA Ad Creative Playbook & Storyboards (`docs/marketing/UA_CREATIVE_PLAYBOOK.md`)
Design 15s–30s Video Ad & Playable Ad scripts following proven mobile UA hooks:
- **0s–3s (The Thumb-Stopper / Fail Hook)**: Show a hand making an obvious mistake on a seemingly simple puzzle (or an "IQ 60 vs IQ 140" header) to trigger viewer frustration ("I could solve that easily!").
- **3s–12s (Escalation & Near-Miss)**: Show fast, juicy clearing with escalating combo SFX, ending on one final tricky move with a pulsing finger cursor.
- **12s–15s (Interactive Endcard / CTA)**: "Can You Clear the Board? Play Now Free on Google Play!".

---

## 3. Quality Checklist Before Hand-Off to QA (`unity-qa-auditor`)

1. **Exact Google Play Store Dimensions**:
   - App Icon = `512x512px`
   - Feature Graphic = `1024x500px`
   - Phone Screenshots = `1080x1920px` (`9:16`)
2. **Thumbnail Readability Test**: Icon variants verified at small preview scale (`64x64px`) with high foreground-to-background contrast.
3. **Visual Consistency**: Store screenshots reflect genuine art style and palette from `ART_BIBLE.md` while adding punchy marketing headlines.
