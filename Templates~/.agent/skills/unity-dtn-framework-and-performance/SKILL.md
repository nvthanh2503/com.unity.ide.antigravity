---
name: unity-dtn-framework-and-performance
description: Canonical guide and enforcement skill for initializing and inheriting the standard DTN Framework (Assets/ThirdPartities/DTN) in Unity projects, writing compliant DTNWindow/DTNView/DTNTabbarView/DTNLiveData/DTNButton/DTNSoundManagement code, and executing safe, measurable Unity UI & 3D performance optimization (SetPass Calls, Draw Calls, Anti-Jaggy SpriteAtlasV2, 4x MSAA, ASTC_4x4 HQ, Spine POT MipMaps, TMP single-page ASCII, sortingOrder boundaries).
---

# Unity DTN Framework & Performance Optimization Skill

## 1. When to Activate This Skill
Activate this skill **automatically** whenever:
1. Starting a new Unity project or scaffolding core architecture (`Assets/ThirdPartities/DTN`).
2. Writing or refactoring any Unity UI screen, popup, tabbar, button, audio manager, object pool, currency flight effect, or save data system.
3. Auditing or optimizing Unity rendering performance (`SetPass Calls`, `Draw Calls`, `SRP Batcher`, `TextMeshPro` submeshes, `SpriteAtlas`, `ScrollRect` masking, or 3D-vs-UI `sortingOrder` issues).

Always read and enforce:
- `C:\Users\ADMIN\.gemini\config\rules\UNITY_DTN_AND_PERFORMANCE_RULES.md`
- `C:\Users\ADMIN\.gemini\config\templates\Unity_DTN_Base\README_DTN_ARCHITECTURE.md`

---

## 2. Step-by-Step Workflow for New Unity Projects (`DTN` Auto-Provisioning)

### Step 1: Copy the Canonical `DTN` Base Folder
Before creating any project scripts, check if `<UnityProjectPath>/Assets/ThirdPartities/DTN` exists. If not, copy it from the global canonical template:
```powershell
rtk robocopy "C:\Users\ADMIN\.gemini\config\templates\Unity_DTN_Base\Assets\ThirdPartities\DTN" "<UnityProjectPath>\Assets\ThirdPartities\DTN" /E /NFL /NDL /NJH /NJS
```

### Step 2: Scaffold Project Classes by Inheriting from `DTN`
Never modify files inside `Assets/ThirdPartities/DTN` with project-specific namespaces. Instead, create the project's core layer in `Assets/_Game/Scripts/` (or project script root) inheriting directly from `DTN`:

| Subsystem | Base `DTN` Class | Project Derived Class / Pattern |
| :--- | :--- | :--- |
| **Root Window** | `DTNWindow` (+ `DTNInitView`) | `<Prefix>Window : DTNWindow` on Root `Canvas` (`sortingOrder = 100`) |
| **View Registry & Auto-Sync** | `DTNViewInfoSystem` (+ `AssetPostprocessor`) | `ViewInfoSystem.asset` mapping `ViewName` -> `Views/<ClassName>`, auto-synced from `Resources/Views/` without touching Scenes/Prefabs |
| **Bottom Nav Container** | `DTNTabbarView` | `<Prefix>MenuView : DTNTabbarView` (`Content/TapBarContent` + `Content/Down`) |
| **Screens & Popups** | `DTNView` | `<Prefix>HomeView`, `<Prefix>PauseView`, `<Prefix>WinView : DTNView` |
| **Daily Reward / Wheel** | `DTNDailyRewardPopUp` / `DTNPickerWheelPopUp` | Inherit or customize via `DTNView` + `DTNLiveData` |
| **Reactive Data** | `DTNLiveData<T>` | `<Prefix>DataSystem : DTNMono` holding `DTNLiveData<int>.Create(...)` |
| **Buttons** | `DTNButton` / `DTNHomeButton` | Attach component to UI buttons; wire `btn.Callback_OnClick = ...` in `Init()` |
| **Audio** | `DTNSoundManagement` | `<Prefix>SoundManagement : DTNSoundManagement` (set `DTNSoundManagement.Instance = this;`, override `PlayButton()`, `PlaySound()`) |
| **Haptics** | `DTNHapticManagement` / `Vibration` | `DTNHapticManagement.Instance.VibrateCustom(25)`, `ToggleHaptics()`, `isHaptics` (`DTNLiveData<bool>`) |
| **In-App Purchase (IAP)** | `DTNInAppManagement`, `DTNInApp`, `IAPManager`, `IAPSetting` | `Resources/IapSettings.asset`, `DTNInAppManagement.Instance.GetPrice(sku)`, `DTNInAppManagement.Instance.InApp(sku, callback)` |
| **Root Coordinator & QA TestMode** | `DTNMono` | `<Prefix>GameController` (`[SerializeField] bool testMode = false`, `TestMode`, `OnTestModeChanged`, live `OnValidate` + `OpenTestLevelPicker()` — strictly controls QA HUD & Cheats ONLY, decoupled from Ads) |
| **QA Test HUD & Level Cheat Modal** | `DTNMono` / `DTNView` | `<Prefix>TestHudOverlay` (zero-GC FPS pill + `LV` cheat button under `<Prefix>Window`, 0 nested Canvas, `SetActive(false)` when `TestMode == false`) + `<Prefix>TestLevelPickerView : DTNView` (`Resources/Views/`, direct level input, `-10/-1/+1/+10`, presets, `Win Now`, `+Coins`, `+Boosters`, AND live `Ads: LIVE \| TEST \| OFF` switcher calling `AdManagement.SetAdsMode(...)`) |
| **UMP Consent (EEA/UK GDPR)** | `DTNMono` (+ `unity-ads-iap-firebase-tracking`) | `<Prefix>UmpConsentManager : DTNMono` (compile-safe `#if GOOGLE_MOBILE_ADS \|\| GLEY_ADMOB`, runs `ConsentInformation.Update` -> `LoadAndShowConsentFormIfRequired` BEFORE Gley/AdMob init [skipped ONLY when `AdsMode == BypassAllAds`] + Consent Mode v2 sync + auto-hidden/shown `Privacy Settings` button in `<Prefix>SettingView`) |
| **Ads Mediation & Release Guard** | `DTNMono` (+ `Gley.MobileAds`) | `<Prefix>AdManagement : DTNMono` owns `[SerializeField] DTNAdsMode adsMode = LiveProduction` (`LiveProduction` / `TestAds` / `BypassAllAds`), `SetAdsMode(...)`, 6-gate Interstitial, strict No-Interstitial-Fallback Rewarded; paired with `<Prefix>ReleaseBuildGuard : IPreprocessBuildWithReport` preventing accidental Release builds with `TestMode == true` or `AdsMode != LiveProduction` |
| **Localization (14 Langs)** | `DTNLocalization`, `DTNLanguage` | `DTNLocalization.SetLanguage(lang)`, `NextLanguage()`, `Get(key)`, `LocalizeHierarchy(transform)`, `OnLanguageChanged` |
| **Object Pooling** | `DTNPoolingGameManager`, `DTNPoolingGameItem`, `IDTNPoolable`, `DTNMono` | `Prewarm<T>()`, `SpawnPooled<T>()`, `SpawnByKey<T>()`, `DespawnPooled()`, `DespawnAllActive()`, `IDTNPoolable` (`OnSpawnFromPool` / `OnReturnToPool`) |
| **Coin Flight VFX** | `DTNMoveCoinBase` | `<Prefix>MoveCoin : DTNMoveCoinBase` (Cubic Bezier + `DOLocalRotate` + `GetTargetBaseScale`) |
| **Scroll & Recycle Lists** | `RecycleGridLayoutGroup`, `DTNInnerScrollRect`, `IDataSource` | Virtualized grid/list for Shop & Ranking views |
| **Formatting Utilities** | `DTNNumber`, `DTNDate`, `DTNNotification` | `DTNNumber.FormatMoney(coins)` (`1.5K`, `2M`), `DTNNumber.FormatTime(sec)`, `DTNDate.GetDayHouseMinSecondString(sec)` |

---

## 3. Mandatory `DTN` Coding Rules (Preventing Common Project Bugs)

1. **`DTNView` Lifecycle & Navigation Stack Discipline (`Init`, `Show`, `Hide`, `Back`, `CloseSelf`):**
   - **DO NOT** call `Show()` inside `Awake()`. `DTNWindow.ShowSubView<T>()` automatically calls `Initialize()` -> `InitIfNeed()` (`Init()` once) -> `Show()`.
   - Put one-time wiring (`Callback_OnClick`, `DTNLiveData.Binding`, static list creation) inside `public override void Init()`.
   - Put per-open state refreshes inside `protected override void Show() { base.Show(); ... }`.
   - Use **`Back()`** to pop and close the top-most sub-view from `_history` (`LastView()`), or **`CloseSelf()`** on a popup's Close (`X`) button so it cleanly invokes `parentView.Back(this)` and removes itself from the parent's history stack.
   - Override `protected override void OnLanguageChanged(DTNLanguage lang)` to refresh dynamic localized strings whenever the player switches languages.
2. **Dual-Mode Tab/Popup Views (`Shop`, `Ranking`):**
   - When a view is used both inside `DTNTabbarView` (`Content/TapBarContent`) and as a standalone popup (`window.ShowSubView(view)`):
     - Check `bool insideTabbar = transform.parent != null && transform.parent.name == "TapBarContent";` in `Show()`.
     - Keep `Content/Down` as the last sibling (`downBar.SetAsLastSibling()`) whenever switching tabs in `DTNTabbarView`.
     - Restore the view back to `_tabbarParent` in `Hide()` when closing from standalone popup mode.
3. **`DTNLiveData<T>` Safe Binding & Unbinding:**
   - **NEVER** pass an inline anonymous lambda to both `Binding` and `UnBinding` (`liveData.UnBinding(x => UpdateUI())` will NOT unbind the original lambda!).
   - **ALWAYS** bind a named method (`liveData.Binding(OnCoinsChanged); this.destroyEvent += () => liveData.UnBinding(OnCoinsChanged);`).
4. **Tilted Canvas, Relative Scale & Mandatory `TextMeshPro` Safety (`Auto Size 36–72`, `80%` Button/BG Bounds, UPPERCASE Titles):**
   - Always use `TextMeshPro` (`TextMeshProUGUI` for UI Canvas, `TextMeshPro` for World-Space 2D/3D) for 100% of in-game text — **NEVER** use legacy `UnityEngine.UI.Text` or `TextMesh`.
   - Always configure UI `TextMeshProUGUI` with **Auto Size `36–72`** (`enableAutoSizing = true`, `fontSizeMin = 36f`, `fontSizeMax = 72f`), size text inside any **Button** or **BG/Banner/Badge** to **`80%` Width × `80%` Height** of its parent (`anchorMin = new Vector2(0.10f, 0.10f)`, `anchorMax = new Vector2(0.90f, 0.90f)`, `offsetMin = Vector2.zero`, `offsetMax = Vector2.zero`), and render **ALL UI Titles** (Popup/Header/Banner/Screen/Section Titles) in **UPPERCASE** (uppercase source string + `fontStyle |= FontStyles.UpperCase` so localization stays uppercase).
   - Always use `DOLocalRotate` (never world `DORotate`) on UI elements inside `ScreenSpaceCamera` canvases.
   - Always cache and multiply `baseScale` (`defaultScale * factor`) instead of hardcoding `Vector3.one`.
5. **`ViewInfoSystem.asset` Auto-Sync (`DTNViewInfoAutoSync` — `AssetPostprocessor` + Manual Menu — Zero Scene/Prefab Mutation):**
   - Whenever creating, renaming, deleting, or moving a `DTNView` prefab inside `Resources/Views/` (including subfolders), `ViewInfoSystem.asset` **MUST** stay synchronized (`ViewName = prefab filename`, `Address = path relative to Resources/` without `.prefab`), otherwise `DTNInitView.Init<T>()` logs `ViewInfo not found for: '<ClassName>'`.
   - Keep `ViewInfoSystem` syncing **decoupled from any SceneBuilder**. `DTN/Editor/DTNViewInfoAutoSync.cs` provides an `AssetPostprocessor` + Menu tool (`DTN/UI/Sync ViewInfoSystem From Resources/Views`) that scans `Resources/Views/` and updates only `ViewInfoSystem.asset` when entries actually change, without ever opening or modifying Prefabs or Scenes.
6. **Zero Runtime `FindAnyObjectByType` / `FindObjectOfType` for `DTNWindow` & `DTNView`:**
   - **NEVER** write `public static <Prefix>Window Instance => FindAnyObjectByType<<Prefix>Window>();` or call `FindAnyObjectByType<<Prefix>InGameView>()` / `FindObjectOfType` from gameplay, VFX, or popup scripts (causes `O(N)` scene scans and silently returns `null` when a `DTNView` is hidden/inactive).
   - **ALWAYS** cache `Instance = this;` inside `<Prefix>Window.Awake()`, expose a fast `GetLoadedSubView<T>()` (iterating `_subViews`) or cached view property on `<Prefix>Window`, and decouple Gameplay-to-UI updates via `C# event / Action` or `DTNLiveData<T>`.

---

## 4. High-Impact Unity Performance Optimization Playbook

When asked to analyze or optimize `SetPass Calls`, `Draw Calls`, or frame time in a Unity game, execute these steps in strict order:

### Step 1: Baseline Profiling & Architecture Inspection
1. Record baseline metrics across all active screens (`Home`, `Shop`, `Rank`, `Popups`, `InGame`, `Pause`):
   - `FPS`, `SetPass Calls`, `Draw Calls`, `SRP Batcher`, `Non-SRP Compatible`, `Triangles`, `Vertices`.
2. Inspect the Camera & Canvas setup:
   - **Never build Gameplay on UI Canvas (`RectTransform` / `UI.Image`):** All gameplay boards, columns/cells, items, characters, and obstacles MUST live in **World-Space 2D/3D (`Transform` + `SpriteRenderer` / `MeshRenderer` + `Collider2D` / `Collider`, `sortingOrder <= 50`)** under `<Prefix>BoardManagement` (even when rebuilding 1:1 from a decompiled APK that used UI Canvas for its board). Reserve `RootCanvas` (`sortingOrder >= 100`) strictly for HUD (`<Prefix>InGameView`) and Popups (`DTNView`).
   - Is `Main Camera` rendering both World-Space 2D/3D objects and a `ScreenSpaceCamera` Root `Canvas`?
   - Check the maximum `sortingOrder` of World-Space renderers (`MeshRenderer`, `SpriteRenderer`, 3D `TextMeshPro` with `ZTest = Disabled`). Ensure the Root `Canvas` `sortingOrder` (e.g., `100`) stays strictly above all World-Space sorting orders (`<= 50`).

### Step 2: Eliminate `TextMeshPro` Multi-Page SubMesh Splits (Highest ROI)
1. Inspect the primary `TMP_FontAsset` (`atlasTextureCount`, character distribution across `atlasTextures[0..N]`).
2. If ASCII characters (`0-9`, `A-Z`, `a-z`, `$%+-:./`) are scattered across multiple dynamic atlas pages (`Page 0..5`), every number/timer/price label spawns `TMP SubMeshUI` / `TMP SubMesh` objects, multiplying SetPass calls.
3. **Fix:** Ensure the primary `TMP_FontAsset` uses a `2048x2048` atlas and pre-populates all 95 printable ASCII characters (`U+0020..U+007E`) onto **Atlas Page 0** first, relegating CJK/Thai/extended glyphs to `fallbackFontAssetTable`.

### Step 3: Pack UI/Gameplay/Effects Sprites with Anti-Jaggy `SpriteAtlasV2`
1. Enable `EditorSettings.spritePackerMode = SpritePackerMode.SpriteAtlasV2` and author true **`.spriteatlasv2`** assets (`SpriteAtlasAsset.Save` + `SpriteAtlasImporter`; delete any legacy V1 `.spriteatlas` counterpart).
2. Exclude huge standalone backdrops (`area > 300,000 px` or `maxSide > 1024px`) from atlases, then configure every `.spriteatlasv2` identically to the anti-jaggy studio standard:
   - `packingSettings`: `padding = 8`, `blockOffset = 1`, `enableRotation = false`, `enableTightPacking = false` (preserves 9-slice borders), **`enableAlphaDilation = true`**.
   - `textureSettings`: `readable = false`, **`generateMipMaps = true`**, `sRGB = true`, **`filterMode = FilterMode.Trilinear`**, **`anisoLevel = 4`**.
   - `DefaultTexturePlatform`, `Android`, `iPhone`: `maxTextureSize = 2048`, **`textureCompression = TextureImporterCompression.CompressedHQ`**, **`compressionQuality = 100`**, `crunchedCompression = false`, mobile format = **`TextureImporterFormat.ASTC_4x4`**.
3. Call `SpriteAtlasUtility.PackAllAtlases`. Do NOT alter Prefab hierarchies or add `Canvas (overrideSorting = true)` to `DTNView` prefabs.

### Step 3b: Enforce 4× MSAA & Anti-Jaggy Texture / Spine Compression (Rule P9)
Whenever configuring Build Settings, Quality Settings, Sprites, or Spine assets (or fixing jagged/aliased visuals on mobile):
1. **4× MSAA & Anisotropic Filtering:**
   - `Assets/Settings/UniversalRP.asset`: `m_MSAA = 4`, `m_RenderScale = 1`, `m_UseFastSRGBLinearConversion = 0`.
   - `ProjectSettings/QualitySettings.asset` (ALL tiers `Very Low..Ultra`): `antiAliasing = 4`, `anisotropicTextures = 1` (`Enable`), `globalTextureMipmapLimit = 0`; Main Camera `allowMSAA = true`.
2. **Standalone Sprites (Zero Android RGBA32 Fallback):**
   - `CompressedHQ`, `compressionQuality = 100`, `maxTextureSize = 2048`, `crunchedCompression = false`, `sRGBTexture = true`, `alphaIsTransparency = true`.
   - **POT sprites:** `mipmapEnabled = true`, `mipmapFilter = BoxFilter`, `mipMapBias = -0.35f`, `filterMode = FilterMode.Trilinear`, `anisoLevel = 4`.
   - **NPOT standalone sprites:** `mipmapEnabled = false`, `filterMode = FilterMode.Bilinear`, `anisoLevel = 1` (prevents Android silently falling back to uncompressed RGBA32!).
   - **Android & iPhone overrides:** **`ASTC_4x4` (Quality 100)** for ALL Gameplay/UI/Icons/Buttons/Popups/VFX; **`ASTC_6x6` (Quality 100)** ONLY for large full-screen backdrops/floors/soft glows.
3. **Spine Atlas & Modular Character Textures:**
   - Convert NPOT to POT (`npotScale = ToNearest` if `maxDim <= lowerPot * 1.15f`, else `ToLarger`) so GPU generates real POT MipMaps without RGBA32 fallback.
   - Set `textureType = Default`, `sRGBTexture = true`, `mipmapEnabled = true`, `mipmapFilter = BoxFilter`, `mipMapBias = -0.35f`, `filterMode = FilterMode.Trilinear`, `anisoLevel = 4`, `maxTextureSize = 2048`, `CompressedHQ (100)`, Android/iOS **`ASTC_4x4` (Quality 100)**.
   - **Alpha Safety:** Strictly preserve each project's Spine shader mode — `alphaIsTransparency = false` for PMA (`_StraightAlphaInput = 0`), `alphaIsTransparency = true` for Straight-Alpha (`_StraightAlphaInput = 1`).

### Step 4: Replace Stencil `Mask` with `RectMask2D` on Rectangular ScrollViews
- Replace `Mask` + invisible `Image` on rectangular `ScrollRect` viewports with `RectMask2D` to eliminate 2 Stencil SetPass calls per ScrollView.

### Step 5: Verify Visually & Quantitatively
- Capture Play Mode screenshots and compile a **Before vs. After** table proving SetPass/DrawCall reductions with **0 visual or Z-order regressions**.
