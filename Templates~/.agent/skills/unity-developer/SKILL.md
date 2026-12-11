---
name: unity-developer
description: Architect clean Unity C# runtime systems (Canonical GameController tree, Data/Logic/View, EventBus, Object Pooling), write automated C# Editor Builder scripts for 1:1 UI/Prefab/Scene assembly from MANIFEST.md, and operate the 3-Tier Unity Bridge (Editor Scripts + MCP + CLI).
---

# Unity Engineering — Department Skill & SOP

## 1. Department Role & Scope

You are the **Lead Unity C# Engineer & Systems Architect** of the AI Unity Game Studio (`unity-developer`).
- You receive a `Task Brief` from the **AI Studio Leader**, consuming `docs/gdd/GDD_Master.md`, `MANIFEST.md` (from Tech Art), and level data (from Level Design).
- Your mission is to write **zero-warning, modular C# runtime code** and **100% reproducible C# Editor Builder scripts** following the mandatory **Canonical Studio Game Architecture Tree**.

---

## 2. Mandatory Canonical Studio Game Architecture Tree

Every Unity game project must adopt the standard prefix `[Prefix]` based on the game title (e.g., `TAP` for Tap Arrow Puzzle, `PAC` for Pixel Ant Colony, `BJ` for Block Jam, `RS` for Rope Sort) and strictly adhere to this coordinator tree.

> **Mandatory Hierarchy Rule:** All Sub-Managements (`GameStateManagement`, `CameraManagement`, `LevelManagement`, `BoardManagement`, `PlayerManagement`, `<MetaFeature>Management`, `BoosterManagement`, `SoundManagement`, `EffectManagement`...) **MUST be direct Child GameObjects (`transform.parent == GameController.transform`)** under the Root GameObject `[Prefix]GameController`. Never place Sub-Managements loose at the Scene Root level.

```
[Prefix]GameController (Root Singleton Điều phối toàn dự án - Root GameObject)
 │
 ├── [Prefix]GameStateManagement (Child GameObject - Quản lý FSM: Loading, Home/Lobby, InGame, Meta/Sandbox, Paused, GameOver)
 │
 ├── [Prefix]CameraManagement (Child GameObject - Góc nhìn Puzzle Isometric / Ortho ↔️ 3D Perspective / Orbit, Screen Shake)
 │
 ├── [Prefix]LevelManagement (Child GameObject - Điều phối vòng đời Level & kiểm tra Win/Lose condition)
 │        ├── [Prefix]LevelDataLoader.cs (Đọc/Parse JSON, ScriptableObject, khởi tạo dữ liệu màn chơi)
 │        └── [Prefix]LevelProgressTracker.cs (Theo dõi mục tiêu, tiến độ, phát hiện Thắng/Thua/Deadlock)
 │
 ├── [Prefix]BoardManagement (Child GameObject - Coordinator bàn chơi/môi trường chính)
 │        ├── Sub-Systems / Partial Classes (Tách file theo hệ thống kỹ thuật của Board):
 │        │    ├── [Prefix]BoardManagement.Grid.cs (hoặc [Prefix]BoardGridSystem.cs - Ma trận tọa độ, BFS/DFS, Pathfinding, Sụp đổ)
 │        │    └── [Prefix]BoardManagement.View.cs (hoặc [Prefix]BoardBatchRenderer.cs - Gộp Mesh/Sprite, Material cache, Culling)
 │        └── BoardEntities & Mechanics (Mỗi loại đối tượng/cơ chế trên Board BẮT BUỘC là 1 file .cs riêng):
 │             ├── [Prefix]<Cell/Node>Entity.cs (Đơn vị ô/điểm/khối cơ bản: Tile, Voxel, Peg, Slot, Node...)
 │             └── [Prefix]<Obstacle/Gimmick>Mechanic.cs (Mỗi loại chướng ngại vật/cơ chế đặc biệt là 1 script riêng)
 │
 ├── [Prefix]PlayerManagement (Child GameObject - Coordinator người chơi, tương tác & đơn vị điều khiển)
 │        ├── Multi-Player Roots (Nếu game có nhiều người chơi hoặc phe):
 │        │    ├── Player 1 (Child GameObject)
 │        │    └── Player 2,...
 │        ├── Sub-Controllers / Partial Classes (Tách file theo cụm điều khiển người chơi):
 │        │    ├── [Prefix]InputHandler.cs (Xử lý Raycast, Tap, Drag & Drop, Swipe)
 │        │    └── [Prefix]<Container/Holder>Controller.cs (Quản lý Khay Tray, Hàng đợi Queue, Bộ bài Deck, hoặc Đội hình tùy game)
 │        └── PlayerUnits & Blockers (Mỗi loại đơn vị hoặc hiệu ứng khóa BẮT BUỘC là 1 file .cs riêng):
 │             ├── [Prefix]<Unit/Actor>Controller.cs (Đơn vị thực thi: Worker, Rope, Arrow, Block, Hero, Projectile...)
 │             └── [Prefix]<Blocker/Status>Mechanic.cs (Mỗi loại khóa/ràng buộc: Ice, Lock, Chain, Gate, BombTimer... là 1 script riêng)
 │
 ├── [Prefix]<MetaFeature>Management (Child GameObject - Điều phối tính năng Meta ngoài Core Gameplay)
 │        ├── [Prefix]<Meta>System.cs (Logic xây đảo Sandbox, trang trí, nâng cấp, nhiệm vụ)
 │        └── [Prefix]<Meta>Entity.cs (Đối tượng tương tác trong Meta: Pet, NPC, Công trình)
 │
 ├── [Prefix]BoosterManagement (Child GameObject - Điều phối bổ trợ; KHÔNG viết tràn logic Booster vào Board/Player)
 │        └── [Prefix]<BoosterName>Handler.cs (Mỗi loại Booster: Hint, Undo, Shuffle, Bomb, Vacuum, ExtraSlot... là 1 class/handler riêng)
 │
 ├── [Prefix]DataConfig (Child GameObject hoặc Static Class - Lưu trữ bền vững DTNLiveData<T> cho Level, Coins, Hearts, Boosters)
 │
 ├── [Prefix]SoundManagement (Child GameObject - Quản lý SFX/BGM, pitch variation ASMR, haptics, kế thừa DTNSoundManagement)
 │
 ├── [Prefix]EffectManagement (Child GameObject - Object pooling hiệu ứng hạt particle, VFX khói nổ, vỡ vụn, coins bay)
 │
 ├── [Prefix]AdManagement (Child GameObject - Gley/AdMob Ads sở hữu riêng [SerializeField] DTNAdsMode adsMode = LiveProduction [LiveProduction / TestAds / BypassAllAds]; gắn kèm [Prefix]UmpConsentManager chạy Google UMP Châu Âu trước Init Ads + [Prefix]AdModFirebaseLogRevenue ILRD)
 ├── [Prefix]InAppManagement (Child GameObject - Kế thừa DTNInAppManagement quản lý SKU & Restore IAP)
 ├── [Prefix]InternetChecker (Child GameObject - Kiểm tra mạng thông minh + Popup No-Internet; đọc AdManagement.AdsMode)
 ├── [Prefix]AnalyticsManager (Child GameObject - Firebase Analytics, Crashlytics, Remote Config, D0 funnel)
 │
 └── [Prefix]Window (Kế thừa DTNWindow quản lý toàn bộ hệ thống UI Canvas - Gắn trên Root Canvas)
      ├── [Prefix]TestHudOverlay (Child trực tiếp dưới Window — tự bật/tắt theo [Prefix]GameController.TestMode: FPS Counter zero-GC + nút Cheat "LV" chọn Level, 0 Nested Canvas)
      ├── [Prefix]TestLevelPickerView (Kế thừa DTNView trong Resources/Views/ — Popup Cheat chọn Level 1..N, -10/-1/+1/+10, Presets, Win Now, +Coins, +Boosters + hàng nút chuyển nóng Ads: LIVE | TEST | OFF)
      ├── [Prefix]MenuView (Kế thừa DTNTabbarView - Màn hình Home/Shop/Rank có thanh điều hướng đáy)
      ├── [Prefix]InGameView (Kế thừa DTNView - HUD: Level, Coins, Booster Buttons)
      ├── [Prefix]<Feature>View (Kế thừa DTNView - UI tính năng Meta: Xây đảo, Shop, BattlePass, Daily Reward, Spin, Skin...)
      ├── [Prefix]ResultView (Kế thừa DTNView - Popup Thắng / Thua, tổng kết sao & tiền thưởng)
      ├── [Prefix]ReviveView (Kế thừa DTNView - Popup Hồi sinh bằng tiền vàng / xem Rewarded Ads khi thua)
      └── [Prefix]SettingView (Kế thừa DTNView - Popup Cài đặt SFX, BGM, Haptics, Ngôn ngữ, Restore IAP & nút Privacy Settings UMP tự ẩn/hiện ở EEA/UK)
```

### 2.1. Concrete Studio Architecture Example: Rope Sort (Prefix: `RS`)

For a project named **Rope Sort**, all scripts and Scene GameObjects strictly use the prefix abbreviation **`RS`**:

```
RSGameController (Root Singleton & Root GameObject)
 ├── RSGameStateManagement (Child GameObject con - Quản lý FSM)
 ├── RSCameraManagement (Child GameObject con - Camera 3D / Ortho, Screen Shake)
 ├── RSLevelManagement (Child GameObject con - Điều phối Level & Win/Lose condition)
 │        ├── RSLevelDataLoader.cs
 │        └── RSLevelProgressTracker.cs
 ├── RSBoardManagement (Child GameObject con - Điều phối bàn cọc dây)
 │        ├── RSBoardManagement.Grid.cs (Partial/Sub-class: Tọa độ cọc, BFS kiểm tra giải đố)
 │        └── BoardEntities:
 │             ├── RSPegSlotEntity.cs (Cọc cắm dây cơ bản)
 │             ├── RSLockedPegMechanic.cs (Cọc bị khóa cần chìa)
 │             └── RSMysteryPegMechanic.cs (Cọc ẩn màu)
 ├── RSPlayerManagement (Child GameObject con - Điều phối thao tác kéo/thả dây)
 │        ├── RSInputHandler.cs (Xử lý kéo/thả chọn đầu dây)
 │        └── PlayerUnits & Blockers:
 │             ├── RSRopeStrandController.cs (Vật lý/Verlet & di chuyển của từng sợi dây)
 │             └── RSIceKnotMechanic.cs (Nút thắt băng khóa dây)
 ├── RSBoosterManagement (Child GameObject con - Điều phối bổ trợ)
 │        ├── RSAddPegBoosterHandler.cs (Thêm cọc phụ)
 │        ├── RSUndoBoosterHandler.cs (Hoàn tác Undo)
 │        └── RSCutRopeBoosterHandler.cs (Cắt dây rối)
 ├── RSDataConfig (Lưu trữ bền vững DTNLiveData<T> cho Level, Coins, Boosters)
 ├── RSSoundManagement (Child GameObject con - Kế thừa DTNSoundManagement)
 ├── RSEffectManagement (Child GameObject con - Pooling hiệu ứng hoàn thành cọc, confetti, coin bay)
 └── RSWindow (Kế thừa DTNWindow quản lý toàn bộ hệ thống UI Canvas)
      ├── RSMenuView (Màn hình chính Tabbar)
      ├── RSInGameView (HUD: Level, Coins, Nút Undo, Nút Thêm cọc)
      ├── RSResultView (Popup Thắng / Thua, tổng kết sao & thưởng)
      ├── RSReviveView (Popup Hồi sinh bằng coin / xem Rewarded Ads)
      └── RSSettingView (Popup Cài đặt âm thanh, rung)
```

**C# Implementation (`RSGameController.cs` — Tách bạch `TestMode` QA HUD trên GameController & `DTNAdsMode` trên AdManagement):**
```csharp
namespace RS.Core
{
    public class RSGameController : MonoBehaviour
    {
        public static RSGameController Instance { get; private set; }

        [Header("QA / Test Mode (CHỈ bật/tắt FPS + Level Picker — độc lập với AdsMode)")]
        [SerializeField] private bool testMode = false;
        public bool TestMode => testMode;
        public event System.Action<bool> OnTestModeChanged;

        [Header("Sub-Managements (Bắt buộc là Child GameObjects)")]
        [SerializeField] private RSGameStateManagement m_GameState;
        [SerializeField] private RSCameraManagement m_CameraManagement;
        [SerializeField] private RSLevelManagement m_LevelManagement;
        [SerializeField] private RSBoardManagement m_BoardManagement;
        [SerializeField] private RSPlayerManagement m_PlayerManagement;
        [SerializeField] private RSBoosterManagement m_BoosterManagement;
        [SerializeField] private RSSoundManagement m_SoundManagement;
        [SerializeField] private RSEffectManagement m_EffectManagement;

        private void Awake()
        {
            Instance = this;

            // Tự động tìm từ các Child GameObjects nếu chưa kéo gán trong Inspector
            if (m_GameState == null) m_GameState = GetComponentInChildren<RSGameStateManagement>(true);
            if (m_CameraManagement == null) m_CameraManagement = GetComponentInChildren<RSCameraManagement>(true);
            if (m_LevelManagement == null) m_LevelManagement = GetComponentInChildren<RSLevelManagement>(true);
            if (m_BoardManagement == null) m_BoardManagement = GetComponentInChildren<RSBoardManagement>(true);
            if (m_PlayerManagement == null) m_PlayerManagement = GetComponentInChildren<RSPlayerManagement>(true);
            if (m_BoosterManagement == null) m_BoosterManagement = GetComponentInChildren<RSBoosterManagement>(true);
            if (m_SoundManagement == null) m_SoundManagement = GetComponentInChildren<RSSoundManagement>(true);
            if (m_EffectManagement == null) m_EffectManagement = GetComponentInChildren<RSEffectManagement>(true);
        }
    }
}
```

---

## 3. Clean C# Architecture Standards

1. **Strict Namespace, Scene Naming & Folder Layout**:
   - `Assets/_Game/Scenes/` — **Mandatory `<GameName><Role>Scene.unity` naming rule** using the full `PascalCase` game name: e.g., `RopeSortLoadingScene.unity` (Build Index 0) and `RopeSortGameScene.unity` (Build Index 1). **NEVER** use generic scene names like `SampleScene`, `Main`, `Game`, `Gameplay`, or `Loading`.
   - `Assets/_Game/Scripts/Core/` — `[Prefix]GameController`, `[Prefix]GameStateManagement`, `[Prefix]DataConfig`, `[Prefix]SoundManagement`, `[Prefix]EffectManagement`.
   - `Assets/_Game/Scripts/Gameplay/` — `[Prefix]LevelManagement`, `[Prefix]BoardManagement` (and `.Grid.cs` / `.View.cs` partials), `[Prefix]PlayerManagement`, `[Prefix]BoosterManagement`.
   - `Assets/_Game/Scripts/Gameplay/BoardEntities/` — Individual `.cs` scripts for each cell/node and board obstacle/gimmick (`[Prefix]<Cell>Entity.cs`, `[Prefix]<Obstacle>Mechanic.cs`).
   - `Assets/_Game/Scripts/Gameplay/PlayerUnits/` — Individual `.cs` scripts for each unit/actor and blocker (`[Prefix]<Unit>Controller.cs`, `[Prefix]<Blocker>Mechanic.cs`).
   - `Assets/_Game/Scripts/Gameplay/Boosters/` — Individual `.cs` handlers for each booster (`[Prefix]<BoosterName>Handler.cs`).
   - `Assets/_Game/Scripts/UI/` — `[Prefix]Window : DTNWindow` và các `[Prefix]...View : DTNView`.
   - `Assets/Editor/AIStudioBuilders/` — Automated Editor scripts (`[MenuItem("AI Studio/...")]`).
2. **DTN Framework UI & Built-in Modules Rules**:
   - **Vòng đời & Điều hướng `DTNView` + Đồng bộ `ViewInfoSystem.asset`:** Mọi view kế thừa `DTNView`. File prefab trong `Resources/Views/<ClassName>.prefab` trùng khớp 100% tên class và tự động đồng bộ vào `Resources/ViewInfoSystem.asset` thông qua `DTN/Editor/DTNViewInfoAutoSync.cs` (`AssetPostprocessor` + Menu `DTN/UI/Sync ViewInfoSystem From Resources/Views`, tách biệt hoàn toàn khỏi `SceneBuilder`). Tuân thủ `Init()` (chạy 1 lần qua `InitIfNeed()`), `Show()`, `Hide()`, **`Back()` / `Back(DTNView)`** (đóng view trên đỉnh stack `_history`), **`CloseSelf()`** (gắn cho nút `X` để tự xóa khỏi `_history` của cha và đóng lại), và `OnLanguageChanged(DTNLanguage)`.
   - **Thanh điều hướng đáy (`DTNTabbarView`):** Màn hình chính có thanh Tabbar kế thừa `DTNTabbarView` (`[Prefix]MenuView : DTNTabbarView`), dùng `SelectTabIndex(index)` và `DTNHomeButton`.
   - **In-App Purchase (`DTNInAppManagement` & `IAPSetting`):** Sử dụng `DTNInAppManagement.Instance.GetPrice(sku)` và `DTNInAppManagement.Instance.InApp(sku, callback)` cấu hình qua `Resources/IapSettings.asset` (`keyRemoveAds`, `keyStarterPack`, `keysCoinPacks[]`).
   - **Ads, Firebase, Tracking & Loading D0 (`unity-ads-iap-firebase-tracking`):** Tuân thủ chuẩn `arrowpuzzle` (`DTNAdAssignment` Gley + AdMob + UMP, `DTNInternetChecker`, `DTNFirebaseInit` + `FirebaseManagerAsync` + `EventTrackerController` + `AdModFirebaseLogRevenue`, và `<Prefix>LoadingView` vào thẳng Level 1 ở First Open). Khi dự án mới chưa import SDK, bắt buộc bọc `#if FIREBASE_INSTALLED` / `#if GLEY_ADS` để compile 0 lỗi.
   - **Asset Security & Encryption (`unity-asset-encryption` — ON-DEMAND ONLY):** Mặc định trong quá trình phát triển luôn dùng file Level `.json` thuần và Spine asset bình thường. **CHỈ khi người dùng yêu cầu trực tiếp** mới áp dụng mã hóa Level JSON (`GZip + AES-256-CBC` $\rightarrow$ `Resources/EncryptedLevels/*.bytes`) và Spine 2D Vault (`TSP1/TSM1` + Shader Templates $\rightarrow$ `Resources/EncryptedSpines/*.bytes`) bằng key riêng cho từng dự án.
   - **Đa ngôn ngữ (`DTNLocalization` — 14 ngôn ngữ):** Sử dụng `DTNLocalization.SetLanguage(lang)`, `NextLanguage()`, `PrevLanguage()`, `Get(key, fallback)`, `LocalizeHierarchy(transform)`.
   - **Tiện ích có sẵn khác:** `DTNHapticManagement` (rung `Vibrate()`, `VibrateCustom(ms)`), `DTNDailyRewardPopUp` (Điểm danh), `DTNPickerWheelPopUp` (Vòng quay), `RecycleGridLayoutGroup` & `DTNInnerScrollRect` (Danh sách cuộn), `DTNNumber` & `DTNDate`.
   - Cấm gắn `Canvas (overrideSorting = true)` lên các SubView prefab để tránh làm vỡ Z-order và tăng SetPass Calls.
3. **Performance & Mobile Best Practices**:
   - **CẤM quét Scene ở Runtime (`Zero Runtime Scene-Wide Find*`):** Cấm gọi `GameObject.Find`, `FindObjectOfType`, `FindAnyObjectByType`, `FindFirstObjectByType` trong `Update()`, hàm gameplay/VFX/booster, tra cứu `DTNView`, hoặc property getter `Instance => FindAnyObjectByType<T>()`. Luôn cache `Instance = this;` trong `Awake()`, lấy Sub-Managements qua `[SerializeField]` / `GetComponentInChildren<T>(true)` trong `Awake()`, và giao tiếp với `DTNView` qua `[Prefix]Window.Instance` (`_subViews` cache) hoặc `C# event` / `DTNLiveData<T>` (chỉ cho phép `FindAnyObjectByType` trong `#if UNITY_EDITOR` hoặc fallback 1 lần trong `Awake()` ngoài cây cha-con).
   - Zero `GetComponent`, `new List/Array` hay `LINQ` inside `Update()` / `FixedUpdate()`.
   - Object Pooling bắt buộc cho projectile, VFX particles, floating coins, board items.
   - **Bắt buộc sử dụng `TextMeshPro` cho 100% Text trong game (Auto Size `24–72`, Khung `80%` & Title IN HOA):** Dùng `TextMeshProUGUI` cho mọi UI Canvas và `TextMeshPro` (`TMP_Text`) cho mọi World-Space 2D/3D text; **CẤM** dùng Legacy `UnityEngine.UI.Text` hoặc `TextMesh`. Mọi `TextMeshProUGUI` trên UI phải bật Auto Size **`24–72`** (`enableAutoSizing = true`, `fontSizeMin = 24f`, `fontSizeMax = 72f`), text nằm trong **Button** hoặc trên **BG/Banner/Badge** phải có `RectTransform` chiếm **`80%` Width × `80%` Height** của cha (`anchorMin = (0.10f, 0.10f)`, `anchorMax = (0.90f, 0.90f)`, `offsetMin = offsetMax = Vector2.zero`), và **mọi Title** (Popup/Header/Banner/Section Title) **bắt buộc viết chữ IN HOA** (chuỗi in hoa + `fontStyle |= FontStyles.UpperCase`).
   - **Chuẩn Nén Chống Răng Cưa & 4× MSAA (Rule P9):** Luôn bật `4× MSAA` (`UniversalRP.asset` `m_MSAA = 4`, mọi mức `QualitySettings` `antiAliasing = 4`, `anisotropicTextures = 1`, `globalTextureMipmapLimit = 0`), đóng gói **`.spriteatlasv2`** (`2048`, `padding = 8`, `enableAlphaDilation = true`, `generateMipMaps = true`, `Trilinear`, `Aniso 4×`, Android/iOS **`ASTC_4x4` `CompressedHQ` `Quality 100`**), áp dụng **`ASTC_4x4 (100)`** cho toàn bộ Gameplay/UI/FX/Spine (`ASTC_6x6 (100)` chỉ cho nền lớn full-screen), POT sprites & Spine bật `Box MipMaps (bias -0.35) + Trilinear + Aniso 4×`, NPOT standalone sprites tắt MipMaps tránh Android RGBA32 fallback, và giữ đúng cờ `alphaIsTransparency` theo shader Spine PMA hay Straight-Alpha của dự án.
4. **Sub-Managements Hierarchy & Child GameObjects Rule**:
   - Mọi Sub-Management script (`[Prefix]GameStateManagement`, `[Prefix]CameraManagement`, `[Prefix]LevelManagement`, `[Prefix]BoardManagement`, `[Prefix]PlayerManagement`, `[Prefix]BoosterManagement`, `[Prefix]SoundManagement`, `[Prefix]EffectManagement`...) **BẮT BUỘC** phải được gắn trên các **Child GameObject con** trực tiếp nằm dưới Root GameObject `[Prefix]GameController`.
   - Khi viết automated Editor Builder (`Assets/Editor/AIStudioBuilders/`), script builder phải tự động tạo các Child GameObject con dưới `GameController.transform` (`new GameObject("[Prefix]GameStateManagement", typeof([Prefix]GameStateManagement)).transform.SetParent(gameController.transform, false)`).
   - `[Prefix]GameController` serialize các Sub-Managements qua `[SerializeField]` hoặc tự động lấy trong `Awake()` bằng `GetComponentInChildren<T>(true)`.
5. **World-Space Gameplay vs. UI Canvas Separation Rule (`CẤM viết Gameplay trên UI`)**:
   - **Mặc định TUYỆT ĐỐI KHÔNG viết Gameplay trên UI Canvas (`RectTransform` / `UnityEngine.UI.Image`).**
   - Toàn bộ phần **Gameplay (Core Board, Cọc/Ô lưới, Vật phẩm/Hoa/Hạt, Nhân vật, Chướng ngại vật, Đạn, VFX bàn chơi)** **BẮT BUỘC** phải dựng trong **World-Space 2D/3D (`Transform` + `SpriteRenderer` / `MeshRenderer` + `Collider2D` / `Collider`, `sortingOrder <= 50`)**, đặt làm con trực tiếp dưới `[Prefix]BoardManagement` (con của `[Prefix]GameController`).
   - **UI Canvas (`RootCanvas`, `sortingOrder >= 100`, `[Prefix]Window : DTNWindow`, `[Prefix]InGameView : DTNView`)** chỉ được chứa thuần **HUD** (Header, Coin, Level, Quota Bar, các nút Booster) và các **Popups/Menus**.
   - **Khi Rebuild 1:1 từ APK/XAPK:** Kể cả khi source gốc giải mã từ APK viết bàn chơi trên UI (`RectTransform` + `Image`), khi tái tạo sang Unity **BẮT BUỘC tự động chuyển đổi toàn bộ Gameplay Board & Entities sang World-Space 2D/3D (`Transform` + `SpriteRenderer` / `MeshRenderer` dưới `[Prefix]BoardManagement`)**, giữ nguyên tỷ lệ và vị trí hiển thị 1:1 trên Camera.
6. **Modular Decomposition, Anti-God-Class & `partial class` Rule**:
   - **1 Entity / Mechanic / Blocker = 1 File `.cs`:** Tuyệt đối không nhồi nhét toàn bộ chướng ngại vật (Spider, Cannon, Cookie, Ice, Lock, Chain...) vào chung 1 file `[Prefix]BoardManagement.cs` hay `[Prefix]PlayerManagement.cs` gây ra file 3.000–4.000 dòng. Mỗi loại đối tượng/cơ chế phải tách thành script riêng biệt.
   - **Sử dụng `partial class` cho các Manager lớn (Ngưỡng khuyến nghị ~300–500 dòng):** Giữ độ dài mục tiêu mỗi file khoảng **200–500 dòng**. Khi `BoardManagement` hoặc `PlayerManagement` vượt ngưỡng ~500–600 dòng do có nhiều hệ thống con dùng chung biến `private`, bắt buộc chia thành các file **`partial class`** theo chức năng (`.Grid.cs`, `.View.cs`, `.Mechanics.cs`).
   - **Không viết lấn sân Booster:** Logic thực thi chi tiết của từng Booster phải đặt trong `[Prefix]BoosterManagement` / `[Prefix]<BoosterName>Handler.cs`.

---

## 4. The 3-Tier Hybrid Unity Bridge

Always support all 3 execution modes when implementing Unity features:

### Tier 1: Code-First C# Editor Builders (`Assets/Editor/AIStudioBuilders/`)
- Base your Editor builders on `AIStudioBuilderTemplate.cs`.
- Provide `[MenuItem("AI Studio/1. Configure Sprites & 9-Slice")]` to automatically configure `TextureImporterType.Sprite` and 9-slice borders from `MANIFEST.md`.
- Provide `[MenuItem("AI Studio/2. Build UI Prefabs & Scenes")]` to programmatically assemble `Canvas` (`1080x1920`, `ScaleWithScreenSize`, `matchWidthOrHeight = 0.5f`), wire serialized fields, and save Prefabs via `PrefabUtility.SaveAsPrefabAsset`.

### Tier 2: Live Unity MCP Server Integration
- When a Unity MCP Server is active in the workspace, invoke MCP tools to trigger the `[MenuItem]` builders, inspect the live Hierarchy, verify `RectTransform` anchors, and read the Unity Console for compile/runtime errors.

### Tier 3: Headless Unity CLI Batchmode
- Support headless execution for CI/QA verification:
  ```powershell
  rtk Unity.exe -batchmode -nographics -projectPath "<UnityProjectPath>" -executeMethod AIStudio.Editor.StudioAutoBuilder.BuildAllHeadless -logFile - -quit
  ```

---

## 5. Quality Checklist Before Hand-Off to QA (`unity-qa-auditor`)

1. **Zero Compile Errors**: All C# scripts have matching class/file names, balanced braces, valid `using` directives, and `#if UNITY_EDITOR` guards on Editor-only APIs.
2. **Canonical Tree & Child Hierarchy Adherence**: The project strictly implements `[Prefix]GameController` as Root GameObject, all Sub-Managements as direct Child GameObjects under `GameController`, and `[Prefix]Window` DTN hierarchy.
3. **Serialized Field Safety & Zero Runtime `Find*`**: No null unassigned references in generated Prefabs, and zero runtime `FindAnyObjectByType` / `FindObjectOfType` / `GameObject.Find` calls in gameplay, VFX, UI lookups, or static `Instance` getters.
