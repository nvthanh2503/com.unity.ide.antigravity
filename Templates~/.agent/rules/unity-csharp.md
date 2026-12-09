# Unity C# Canonical Game Architecture & Coding Standards (`unity-csharp.md`)

> **Status:** Active (`always_on`)  
> **Scope:** Mọi dự án Unity mới và hiện có trong toàn hệ thống Antigravity IDE.  

Tất cả các dự án Unity đều phải tuân thủ nghiêm ngặt **Kiến trúc Cây Điều phối Chuẩn (Canonical Studio Architecture)** với tiền tố viết tắt tên game `[Prefix]` (ví dụ: `TAP` cho Tap Arrow Puzzle, `PAC` cho Pixel Ant Colony, `BJ` cho Block Jam, `RS` cho Rope Sort...).

---

## 1. CÂY KIẾN TRÚC ĐIỀU PHỐI CHUẨN (CANONICAL STUDIO ARCHITECTURE)

> **Quy tắc bắt buộc về Hierarchy:** Toàn bộ các Sub-Managements (`GameStateManagement`, `CameraManagement`, `LevelManagement`, `BoardManagement`, `PlayerManagement`, `<MetaFeature>Management`, `BoosterManagement`, `SoundManagement`, `EffectManagement`...) **BẮT BUỘC là GameObject con (Child Objects: `transform.parent == GameController.transform`)** trực tiếp nằm dưới Root GameObject `[Prefix]GameController`. Tuyệt đối không để các Sub-Managements trôi nổi ở Scene Root level.
>
> **Quy tắc bắt buộc Tách biệt World-Space Gameplay vs. UI Canvas (`CẤM viết Gameplay trên UI`):**
> - **Mặc định TUYỆT ĐỐI KHÔNG viết Gameplay trên UI Canvas (`RectTransform` / `UnityEngine.UI.Image`).**
> - Toàn bộ phần **Gameplay (Core Board, Cọc/Ô lưới, Vật phẩm, Nhân vật, Chướng ngại vật, Đạn, VFX bàn chơi)** **BẮT BUỘC** dựng trong **World-Space 2D/3D (`Transform` + `SpriteRenderer` / `MeshRenderer` + `Collider2D` / `Collider`, `sortingOrder <= 50`)**, đặt làm con trực tiếp dưới `[Prefix]BoardManagement` (hoặc Sub-Management tương ứng dưới `[Prefix]GameController`).
> - **UI Canvas (`RootCanvas`, `sortingOrder >= 100`, `[Prefix]Window : DTNWindow`, `[Prefix]InGameView : DTNView`)** **CHỈ ĐƯỢC PHÉP** chứa thuần **HUD** (Header, Coin, Level text, Thanh tiến độ/Quota, các nút Booster) và các **Popups/Menus**.
> - **Khi Rebuild 1:1 từ APK/XAPK:** Kể cả khi source gốc giải mã từ APK viết bàn chơi trên UI (`RectTransform` + `Image`), khi tái tạo sang Unity **BẮT BUỘC tự động chuyển đổi toàn bộ Gameplay Board & Entities sang World-Space 2D/3D (`Transform` + `SpriteRenderer` / `MeshRenderer` dưới `[Prefix]BoardManagement`)**, giữ nguyên tỷ lệ và vị trí hiển thị 1:1 trên Camera.

```
[Prefix]GameController (Root Singleton Điều phối toàn dự án - Root GameObject)
 │
 ├── [Prefix]GameStateManagement (Child GameObject - Quản lý FSM: Loading, Home/Lobby, InGame, Meta/Sandbox, Paused, GameOver)
 │
 ├── [Prefix]CameraManagement (Child GameObject - Góc nhìn Puzzle Isometric / Ortho ↔️ 3D Perspective / Orbit, Screen Shake)
 │
 ├── [Prefix]LevelManagement (Child GameObject - Điều phối vòng đời Level & kiểm tra Win/Lose condition)
 │        ├── [Prefix]LevelDataLoader.cs (Mặc định đọc/parse file Level .json thuần trong quá trình phát triển)
 │        ├── [Prefix]LevelCrypto.cs (Tùy chọn — CHỈ thêm khi người dùng yêu cầu mã hóa sang Resources/EncryptedLevels/*.bytes)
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
 ├── [Prefix]InAppManagement (Child GameObject - Kế thừa DTNInAppManagement quản lý IAP, RemoveAds, StarterPack, CoinPacks qua Resources/IapSettings.asset)
 │
 ├── [Prefix]AdsManagement / DTNAdAssignment (Child/Persistent GameObject - Gley + AdMob Banner, Inter, Rewarded, AppOpen + DTNInternetChecker)
 │
 ├── [Prefix]TrackingManagement (Child/Persistent GameObject - DTNFirebaseInit, FirebaseManagerAsync, EventTrackerController, AdModFirebaseLogRevenue)
 │
 ├── [Prefix]SoundManagement (Child GameObject - Quản lý SFX/BGM, pitch variation ASMR, kế thừa DTNSoundManagement)
 │
 ├── [Prefix]HapticManagement (Child GameObject - Kế thừa/Gắn DTNHapticManagement quản lý rung phản hồi Vibration)
 │
 ├── [Prefix]EffectManagement (Child GameObject - Object pooling hiệu ứng hạt particle, VFX khói nổ, vỡ vụn, coins bay)
 │
 └── [Prefix]Window (Kế thừa DTNWindow quản lý toàn bộ hệ thống UI Canvas - Gắn trên Root Canvas)
      ├── [Prefix]LoadingView (Kế thừa DTNView - Loading SafeRun: Firebase -> Ads -> Game; First Open vào thẳng Level 1, lần 2 vào Home)
      ├── [Prefix]MenuView (Kế thừa DTNTabbarView - Màn hình Home/Shop/Rank có thanh điều hướng đáy + DTNHomeButton)
      ├── [Prefix]InGameView (Kế thừa DTNView - HUD: Level, Coins, Booster Buttons)
      ├── [Prefix]<Feature>View (Kế thừa DTNView / DTNDailyRewardPopUp / DTNPickerWheelPopUp - UI Meta: Xây đảo, Shop, BattlePass, Daily Reward, Spin, Skin...)
      ├── [Prefix]ResultView (Kế thừa DTNView - Popup Thắng / Thua, tổng kết sao & tiền thưởng)
      ├── [Prefix]ReviveView (Kế thừa DTNView - Popup Hồi sinh bằng tiền vàng / xem Rewarded Ads khi thua)
      └── [Prefix]SettingView (Kế thừa DTNView - Popup Cài đặt bật/tắt SFX, BGM, Haptics, Đổi ngôn ngữ DTNLocalization)
```

### 1.1. Ví Dụ Thực Tế Cụ Thể: Dự Án Rope Sort (Tên Game: `RopeSort` | Tiền tố C#: `RS`)

- **Tên Scene chuẩn (`Assets/_Game/Scenes/`):** Ghép **tên đầy đủ `PascalCase` của game (`<GameName>`) + vai trò Scene (`LoadingScene`, `GameScene`...)** — ví dụ: `RopeSortLoadingScene.unity` (Build Index 0), `RopeSortGameScene.unity` (Build Index 1). **CẤM** đặt tên chung chung như `SampleScene`, `Main`, `Game`, `Loading`.
- **Tên C# Script & GameObject:** Sử dụng tiền tố viết tắt `RS`:

```
RSGameController (Root Singleton Điều phối toàn dự án - Root GameObject)
 ├── RSGameStateManagement (Child GameObject con - Quản lý FSM: Loading, Home, InGame, Paused, GameOver)
 ├── RSCameraManagement (Child GameObject con - Góc nhìn 3D / Ortho, Screen Shake)
 ├── RSLevelManagement (Child GameObject con - Điều phối Level & Win/Lose condition)
 │        ├── RSLevelDataLoader.cs
 │        └── RSLevelProgressTracker.cs
 ├── RSBoardManagement (Child GameObject con - Điều phối bàn cọc dây)
 │        ├── RSBoardManagement.Grid.cs (Partial/Sub-class: Tọa độ cọc, BFS giải đố sort)
 │        └── BoardEntities:
 │             ├── RSPegSlotEntity.cs (Cọc cắm dây cơ bản)
 │             ├── RSLockedPegMechanic.cs (Cọc bị khóa cần chìa)
 │             └── RSMysteryPegMechanic.cs (Cọc ẩn màu)
 ├── RSPlayerManagement (Child GameObject con - Điều phối thao tác gỡ dây)
 │        ├── RSInputHandler.cs (Xử lý kéo/thả chọn đầu dây)
 │        └── PlayerUnits & Blockers:
 │             ├── RSRopeStrandController.cs (Vật lý/Verlet & di chuyển của từng sợi dây)
 │             └── RSIceKnotMechanic.cs (Nút thắt băng khóa dây)
 ├── RSBoosterManagement (Child GameObject con - Điều phối bổ trợ)
 │        ├── RSAddPegBoosterHandler.cs (Thêm cọc phụ)
 │        ├── RSUndoBoosterHandler.cs (Hoàn tác Undo)
 │        └── RSCutRopeBoosterHandler.cs (Cắt dây rối)
 ├── RSDataConfig (Lưu trữ bền vững DTNLiveData<T> cho Level, Coins, Boosters)
 ├── RSSoundManagement (Child GameObject con - Kế thừa DTNSoundManagement, ASMR quấn dây, rung haptics)
 ├── RSEffectManagement (Child GameObject con - Pooling hiệu ứng hoàn thành cọc, confetti, coin bay)
 └── RSWindow (Kế thừa DTNWindow quản lý toàn bộ hệ thống UI Canvas)
      ├── RSMenuView (Màn hình chính Tabbar)
      ├── RSInGameView (HUD: Level, Coins, Nút Undo, Nút Thêm cọc)
      ├── RSResultView (Popup Thắng / Thua, tổng kết sao & thưởng)
      ├── RSReviveView (Popup Hồi sinh bằng coin / xem Rewarded Ads)
      └── RSSettingView (Popup Cài đặt âm thanh, rung)
```

**Mã nguồn C# mẫu chuẩn cho `RSGameController`:**
```csharp
namespace RS.Core
{
    public class RSGameController : MonoBehaviour
    {
        public static RSGameController Instance { get; private set; }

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

## 2. QUY CHUẨN CHI TIẾT TỪNG MODULE

### 2.1. Root Controller & Sub-Managements
1. **`[Prefix]GameController` & Quy tắc Child Objects:**
   - Là Singleton `MonoBehaviour` duy nhất làm điểm tựa (Anchor) điều phối toàn game: `public static [Prefix]GameController Instance { get; private set; }`.
   - **Tất cả Sub-Managements là GameObject con:** Mọi Sub-Management (`GameStateManagement`, `CameraManagement`, `LevelManagement`, `BoardManagement`, `PlayerManagement`, `BoosterManagement`, `SoundManagement`, `EffectManagement`...) **PHẢI là Child GameObject con** của `GameController` trong Scene Hierarchy (`transform.parent == [Prefix]GameController.transform`). Cấm để các Sub-Management phân mảnh trôi nổi ở cấp độ Root của Scene.
   - Giữ tham chiếu trực tiếp đến các Sub-Managements con trong Inspector (`[SerializeField]`) hoặc tự động nạp trong `Awake()` qua `GetComponentInChildren<T>()` / `transform.Find(...)`.
   - Khởi tạo theo thứ tự chuẩn: DataConfig $\rightarrow$ Sound $\rightarrow$ Camera $\rightarrow$ Level/Board $\rightarrow$ UI Window.
2. **`[Prefix]GameStateManagement`:**
   - Quản lý FSM chuyển trạng thái game: `Loading`, `Home`, `InGame`, `Sandbox`, `Paused`, `GameOver`.
   - Bắn event khi đổi state để Camera, UI và Board tự động phản ứng mà không ghép cặp cứng (loose coupling).
3. **`[Prefix]DataConfig`:**
   - Quản lý toàn bộ dữ liệu cấu hình và biến lưu trữ người chơi bằng `DTNLiveData<T>`:
     ```csharp
     public static DTNLiveData<int> CurrentLevel = new DTNLiveData<int>(KeyLevel, 1);
     public static DTNLiveData<int> Coins = new DTNLiveData<int>(KeyCoins, 0);
     ```
   - Tự động lưu trữ PlayerPrefs / Cloud Save khi giá trị thay đổi.
4. **`[Prefix]SoundManagement` & `[Prefix]HapticManagement`:**
   - Âm thanh kế thừa từ `DTNSoundManagement` chuẩn (`DTNSoundManagement.Instance = this;`), hỗ trợ ASMR combo pitch escalation.
   - Rung phản hồi sử dụng `DTNHapticManagement` (`DTNHapticManagement.Instance.Vibrate()`, `VibrateCustom(ms)`, `ToggleHaptics()`, lưu trạng thái qua `DTNLiveData<bool> isHaptics`).
5. **`[Prefix]InAppManagement` (Hệ thống Mua Hàng Trong Ứng Dụng `DTNInAppManagement`):**
   - Kế thừa hoặc gắn `DTNInAppManagement` (kết hợp `IAPManager` & `Resources/IapSettings.asset`).
   - Hỗ trợ sẵn gói `keyRemoveAds`, `keyStarterPack` và mảng `keysCoinPacks[]` đa nền tảng (Android / iOS).
   - Lấy giá hiển thị tự động theo Store: `DTNInAppManagement.Instance.GetPrice(skuKey)`.
   - Gọi thanh toán kèm callback & timeout an toàn: `DTNInAppManagement.Instance.InApp(skuKey, (bool success) => { ... })`.
6. **`DTNAdAssignment` (Ads & Internet Checker) & `DTNFirebaseInit` / `FirebaseManagerAsync` (Tracking & Firebase):**
   - Tuân thủ chuẩn `arrowpuzzle` (chi tiết tại skill `unity-ads-iap-firebase-tracking` và Mục 1.6 `UNITY_DTN_AND_PERFORMANCE_RULES.md`): dùng Gley + AdMob + UMP, `ShowLoadingInterstitialAds(where, onComplete)`, `ShowRewardedVideo(onComplete, onFail, where)` (cấm dùng Inter trả thưởng Rewarded, khóa AppOpen `6s` sau khi đóng Ads/IAP), `DTNInternetChecker` (tự động từ Level 11+, mọi Level khi bấm Rewarded), hàng đợi đệm sự kiện `FirebaseManagerAsync`, và bọc `#if FIREBASE_INSTALLED` / `#if GLEY_ADS` nếu dự án mới chưa import SDK để luôn compile 0 lỗi.
7. **`[Prefix]EffectManagement`:**
   - Áp dụng triệt để Object Pooling (`DTNPoolingGameManager` / `IDTNPoolable`) cho toàn bộ VFX, Particle Systems, Coin Bay (`DTNMoveCoinBase`). Tuyệt đối không `Instantiate` / `Destroy` hạt runtime liên tục.

---

### 2.2. Chuẩn UI Layer, Tabbar, Đa Ngôn Ngữ & Tiện Ích Kế Thừa DTN Framework
1. **`[Prefix]Window : DTNWindow` & `DTNInitView`:**
   - Gắn trên Root `Canvas` (`1080x1920`, `matchWidthOrHeight = 0.5f`) cùng với `DTNInitView` (`Resources/ViewInfoSystem.asset`).
   - Quản lý danh sách `_subViews`, lịch sử điều hướng `_history` và mở popup theo cơ chế Stack an toàn (`ShowSubView<T>()`, `AddSubView(view)`).
2. **Các Màn hình & Popups (`DTNView`) & Tự Động Đồng Bộ `ViewInfoSystem.asset`:**
   - Mọi view kế thừa `DTNView`. Prefab lưu tại `Assets/Resources/Views/<ClassName>.prefab` với tên file trùng 100% tên class C# và bắt buộc đăng ký trong `Resources/ViewInfoSystem.asset` (`DTNViewInfoAutoSync` tự động đồng bộ qua `AssetPostprocessor` + Menu `DTN/UI/Sync ViewInfoSystem From Resources/Views`, **CẤM** nhồi logic đồng bộ `ViewInfoSystem.asset` vào `SceneBuilder`).
   - **Tuân thủ đầy đủ vòng đời & điều hướng Stack của `DTNView`:**
     - `Init()`: Chạy 1 lần duy nhất qua `InitIfNeed()`. Gán listener nút bấm `DTNButton.Callback_OnClick`, đăng ký `DTNLiveData.Binding(...)`, khởi tạo danh sách tĩnh.
     - `Show()`: Cập nhật dữ liệu động mỗi lần hiển thị, tự động chạy tween mở (`modalContainer` + `dimmedBackdrop`), tự động dịch đa ngôn ngữ và gọi `base.Show()`.
     - `Hide()` / `HideImmediate()`: Dừng tween/animation, khóa click chống bấm đúp và đóng View (`base.Hide()`).
     - **`Back()` / `Back(DTNView view)` / `CloseSelf()`**:
       - `Back()`: Tự động đóng sub-view nằm trên đỉnh stack `_history` (`LastView()`), xóa khỏi `_history` và `_subViews`; nếu không còn sub-view con thì lùi về `parentView.Back(this)` hoặc `Hide()`.
       - `CloseSelf()`: Gắn cho nút Đóng (`X`) của Popup để tự gọi `parentView.Back(this)` xóa sạch khỏi stack lịch sử của View cha và đóng lại.
     - `OnLanguageChanged(DTNLanguage lang)`: Hàm `virtual` tự động được gọi khi mở View hoặc khi người chơi đổi ngôn ngữ để cập nhật các chuỗi text động.
   - Cấm gắn `Canvas (overrideSorting = true)` lên các SubView Prefab con để tránh phá vỡ thứ tự Z-order và tăng SetPass Calls.
3. **Thanh Điều Hướng Đáy (`[Prefix]MenuView : DTNTabbarView` & `DTNHomeButton`):**
   - Màn hình chính có thanh Tabbar dưới đáy bắt buộc kế thừa `DTNTabbarView` (`tabbarItems`, `tabContent`, `SelectTabIndex(int index)`, `OnDrawTabbarItem()`, `RemoveAllViews()`).
   - Các nút chuyển tab ở thanh đáy gắn `DTNHomeButton`.
   - Hỗ trợ **Dual-Mode View** (vừa mở làm Tab con trong `TapBarContent`, vừa mở làm Popup độc lập có nút `X` qua `window.ShowSubView<T>()`).
4. **Hệ Thống Đa Ngôn Ngữ Có Sẵn (`DTNLocalization` & `DTNLanguage` — 14 Ngôn Ngữ):**
   - Hỗ trợ sẵn 14 ngôn ngữ (`English`, `Vietnamese`, `ChineseSimplified`, `ChineseTraditional`, `Spanish`, `Portuguese`, `Russian`, `French`, `German`, `Indonesian`, `Japanese`, `Korean`, `Italian`, `Thai`), tự lưu `PlayerPrefs` và bắn event `DTNLocalization.OnLanguageChanged`.
   - API chuẩn: `DTNLocalization.SetLanguage(lang)`, `DTNLocalization.NextLanguage()`, `DTNLocalization.PrevLanguage()`, `DTNLocalization.Get(key, fallback)`, và `DTNLocalization.LocalizeHierarchy(transform)`.
5. **Các Popup Mẫu & Tiện Ích UI Có Sẵn Khác Trong `DTN` (Cấm tự viết lại):**
   - **Điểm danh & Vòng quay:** Kế thừa hoặc dùng `DTNDailyRewardPopUp` (`DTNDailyRewardManager`) và `DTNPickerWheelPopUp` (`DTNLuckyWheelManager`).
   - **Danh sách cuộn tối ưu:** Dùng `RecycleGridLayoutGroup` (`IDataSource`, `ListItemContent`) và `DTNInnerScrollRect` cho Shop / Bảng xếp hạng nhiều phần tử.
   - **Định dạng Số & Ngày giờ:** Dùng `DTNNumber.FormatMoney(coins)` (`1.5K`, `2M`), `DTNNumber.FormatTime(sec)`, và `DTNDate.GetDayHouseMinSecondString(sec)`.

---

### 2.3. Quy Tắc Phân Tách Module, Chống "God-Class" & Sử Dụng `partial class` Linh Hoạt
1. **Tách riêng từng Entity / Mechanic / Blocker (`1 Đối tượng = 1 File .cs`):**
   - **CẤM** viết dồn toàn bộ các loại chướng ngại vật, cơ chế đặc biệt, hoặc đơn vị (như Spider, Cannon, Cookie, WoodBoard, Ice, Lock, Chain, AntWorker, RopeStrand...) vào chung trong 1 file `[Prefix]BoardManagement.cs` hay `[Prefix]PlayerManagement.cs` làm phình file lên hàng nghìn dòng.
   - Mỗi loại Entity, Obstacle, Blocker hoặc Unit phức tạp **BẮT BUỘC** được tách thành class `.cs` độc lập đặt trong thư mục con tương ứng (`Assets/_Game/Scripts/Gameplay/BoardEntities/`, `PlayerUnits/`, `Boosters/`).
2. **Sử dụng `partial class` cho các Manager lớn (Ngưỡng khuyến nghị ~300–500 dòng):**
   - Không đặt giới hạn dòng cơ học làm đứt gãy thuật toán liền mạch, nhưng giữ mục tiêu lý tưởng từ **200–500 dòng/file**.
   - Khi `BoardManagement` hoặc `PlayerManagement` có nhiều hệ thống kỹ thuật con cần truy cập chung biến trạng thái `private` trên cùng 1 `MonoBehaviour` (khi vượt ngưỡng ~500–600 dòng), **BẮT BUỘC** tách thành các file **`partial class`** theo nhóm chức năng (ví dụ: `[Prefix]BoardManagement.cs`, `[Prefix]BoardManagement.Grid.cs`, `[Prefix]BoardManagement.View.cs`, `[Prefix]BoardManagement.Mechanics.cs`).
3. **Không viết lấn sân Booster:**
   - Logic điều khiển và hiệu ứng của từng Booster phải nằm trong nhánh `[Prefix]BoosterManagement` (hoặc các `[Prefix]<BoosterName>Handler.cs`), chỉ gọi các hàm API công khai từ `BoardManagement` hoặc `PlayerManagement`.

---

## 3. QUY TẮC CỐT LÕI VỀ HIỆU NĂNG VÀ C# CONVENTIONS

1. **Zero GC & CẤM Quét Scene (`Find*`) Trong Runtime Gameplay / Property Getter:**
   - **CẤM TUYỆT ĐỐI** gọi `GameObject.Find`, `FindObjectOfType`, `FindAnyObjectByType`, `FindFirstObjectByType`, `FindObjectsOfType`, `FindObjectsByType` trong:
     - `Update()`, `FixedUpdate()`, `LateUpdate()`, Coroutines lặp, hoặc bất kỳ hàm gameplay/VFX runtime nào (thu hoạch, ăn điểm, nhặt vật phẩm, dùng booster, mở/đóng popup).
     - Property getter tĩnh dạng `public static T Instance => FindAnyObjectByType<T>();` (phải gán `Instance = this;` 1 lần trong `Awake()`).
     - Giao tiếp từ Gameplay sang UI (ví dụ cấm `FindAnyObjectByType<[Prefix]InGameView>()` trong `Board`/`Level`/`Effect` vì tốn `O(N)` quét toàn Scene và trả về `null` khi `DTNView` đang `Hide()`).
   - **Cách thay thế chuẩn `O(1)` (`0.000ms`):**
     - Cache Singleton `Instance = this;` trong `Awake()` cho `[Prefix]GameController` và `[Prefix]Window`.
     - Sub-Managements con dưới `GameController`: gán `[SerializeField]` hoặc `GetComponentInChildren<T>(true)` 1 lần duy nhất trong `Awake()`.
     - Truy xuất `DTNView` đang nạp qua `[Prefix]Window.Instance.GetLoadedSubView<T>()` (duyệt danh sách `_subViews` hoặc biến cache trên `Window`), hoặc giao tiếp qua **`C# event / Action`** và **`DTNLiveData<T>`**.
     - *Ngoại lệ duy nhất:* Chỉ được dùng `FindAnyObjectByType` trong Editor Builder (`#if UNITY_EDITOR`) hoặc fallback 1 lần duy nhất trong `Awake()` cho đối tượng ngoài cây cha-con nếu chưa kéo Inspector.
   - Tuyệt đối không dùng `GetComponent`, `new List/Array` hay `LINQ` (`Where`, `Select`, `ToList`) trong `Update()` / `FixedUpdate()`. Sử dụng `TryGetComponent` và cache sẵn component trong `Awake()` / `Init()`.
2. **Cấu trúc Đặt tên C# & Tên Scene (Nomenclature & Scene Naming Rule):**
   - **Quy tắc đặt tên Scene (`<GameName><Role>Scene.unity`):**
     - Mọi file Scene đặt tại `Assets/_Game/Scenes/` **BẮT BUỘC** bắt đầu bằng **tên game đầy đủ dạng `PascalCase` (`<GameName>`)** ghép với vai trò Scene (`LoadingScene`, `GameScene`, `HomeScene`, `MetaScene`...).
     - Ví dụ chuẩn: `RopeSortLoadingScene.unity`, `RopeSortGameScene.unity` (hoặc `TapArrowPuzzleLoadingScene.unity`, `TapArrowPuzzleGameScene.unity`; `PixelPuzzleLoadingScene.unity`, `PixelPuzzleGameScene.unity`).
     - Thứ tự trong `EditorBuildSettings.scenes`: `<GameName>LoadingScene` ở Index `0`, `<GameName>GameScene` ở Index `1`.
     - **CẤM TUYỆT ĐỐI** giữ tên mặc định hoặc đặt tên chung chung dễ trùng lặp khi gộp chung bộ nhiều mini-game như `SampleScene.unity`, `Main.unity`, `Game.unity`, `Gameplay.unity`, `Loading.unity`.
   - **C# Naming Conventions:**
     - Class & GameObject Prefix: Tiền tố viết tắt `[Prefix]` 2–4 ký tự in hoa (`RSGameController`, `RSWindow`).
     - Private Fields: `m_VariableName` (hoặc `[SerializeField] private int m_Count;`).
     - Public Properties: `PascalCase` (`public int ItemCount => m_Count;`).
     - Methods: `PascalCase` (`public void StartGame()`).
     - Constants: `c_ConstantName` hoặc `UPPER_SNAKE_CASE`.
3. **Bắt Buộc Sử Dụng `TextMeshPro` Cho 100% Text Trong Game (`Always Use TextMeshPro` + Auto Size `36–72` & Khung `80%`):**
   - **UI Canvas (`HUD`, `Popups`, `Buttons`, `Labels`):** **BẮT BUỘC** dùng **`TextMeshProUGUI`** (`TMPro.TextMeshProUGUI`).
   - **World-Space 2D/3D (trên vật phẩm, khối hộp, cọc, floating text):** **BẮT BUỘC** dùng **`TextMeshPro`** (`TMPro.TextMeshPro` / `TMP_Text`, `sortingOrder <= 50`).
   - **CẤM TUYỆT ĐỐI** sử dụng Unity Legacy `UnityEngine.UI.Text` hoặc Legacy 3D `TextMesh` khi tạo mới Prefab, Scene hoặc viết C# script.
   - **Chuẩn Auto Size `36–72`, Khung `80%` Trên Button / BG & Tiêu Đề Viết IN HOA (`UPPERCASE`):**
     - Mọi `TextMeshProUGUI` trên UI **BẮT BUỘC** bật Auto Size trong khoảng **`36` đến `72`**: `enableAutoSizing = true`, `fontSizeMin = 36f`, `fontSizeMax = 72f` (chống tràn chữ đa ngôn ngữ và đảm bảo dễ đọc trên màn mobile `1080×1920`).
     - Mọi `TextMeshProUGUI` đặt bên trong **Button** (`Face` / nút bấm) hoặc nằm trên khung **BG / Banner / Pill / Badge** **BẮT BUỘC** có khung `RectTransform` chiếm đúng **`80%` Width × `80%` Height** của vật chứa cha (căn giữa, chừa đều `10%` padding 4 cạnh: `anchorMin = new Vector2(0.10f, 0.10f)`, `anchorMax = new Vector2(0.90f, 0.90f)`, `offsetMin = offsetMax = Vector2.zero`).
     - **Mọi tiêu đề (`Title` của Popup, Screen Header, Banner, Ribbon, Section Title)** **BẮT BUỘC viết chữ IN HOA (`UPPERCASE`)** — vừa dùng chuỗi in hoa (VD: `SETTINGS`, `SHOP`, `VICTORY`, `REVIVE`, `DAILY REWARD`) vừa bật `fontStyle |= FontStyles.UpperCase` trên `TextMeshProUGUI` để tự động giữ chữ in hoa kể cả khi đổi ngôn ngữ (`DTNLocalization`).
4. **Bảo Mật & Mã Hóa Level JSON + Spine 2D Vault (`unity-asset-encryption` — CHỈ LÀM KHI NGƯỜI DÙNG YÊU CẦU):**
   - **Mặc định trong quá trình phát triển:** Luôn sử dụng file Level **`.json` thuần** và Spine asset bình thường để dễ chỉnh sửa/debug. **KHÔNG** tự động mã hóa khi người dùng chưa yêu cầu.
   - **Khi người dùng yêu cầu mã hóa Level JSON:** Mã hóa bằng `GZip + AES-256-CBC` qua `[Prefix]LevelEncryptTool` sang `Resources/EncryptedLevels/level_XX.bytes` và giải mã 100% trên RAM bằng `[Prefix]LevelCrypto` (key riêng từng dự án, obfuscate chống `strings`; bỏ JSON gốc khỏi `Resources/` và `StreamingAssets/`).
   - **Khi người dùng yêu cầu mã hóa Spine 2D:** Đóng gói `.json` + `.atlas.txt` + `.png` vào container `TSP1` (`GZip + AES-256-CBC` + IV riêng theo `SHA-256` + 4-byte prefix) sang `Resources/EncryptedSpines/sp_XXX.bytes` + `sp_manifest.bytes` (`TSM1`), bảo vệ Shader bằng Material Templates trong `Resources/EncryptedSpines/Shaders/`, ngắt mọi tham chiếu trực tiếp tới Spine gốc trong Scene và giải mã trên RAM qua `[Prefix]SpineCrypto` (`markNonReadable: true`).
