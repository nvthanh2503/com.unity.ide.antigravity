# Unity C# Canonical Game Architecture & Coding Standards (`unity-csharp.md`)

> **Status:** Active (`always_on`)  
> **Scope:** Mọi dự án Unity mới và hiện có trong toàn hệ thống Antigravity IDE.  

Tất cả các dự án Unity đều phải tuân thủ nghiêm ngặt **Kiến trúc Cây Điều phối Chuẩn (Canonical Studio Architecture)** với tiền tố viết tắt tên game `[Prefix]` (ví dụ: `TAP` cho Tap Arrow Puzzle, `PAC` cho Pixel Ant Colony, `BJ` cho Block Jam, `RS` cho Rope Sort...).

---

## 1. CÂY KIẾN TRÚC ĐIỀU PHỐI CHUẨN (CANONICAL STUDIO ARCHITECTURE)

```
[Prefix]GameController (Root Singleton Điều phối toàn dự án)
 ├── [Prefix]GameStateManagement (Quản lý FSM: Loading, Home/Lobby, InGame, Meta/Sandbox, Paused, GameOver)
 ├── [Prefix]CameraManagement (Góc nhìn Puzzle Isometric / Ortho ↔️ 3D Perspective / Orbit, Screen Shake)
 ├── [Prefix]LevelManagement (Nạp Level JSON/ScriptableObject, theo dõi tiến độ, kiểm tra Win/Lose condition)
 ├── [Prefix]BoardManagement (Core Board / Ma trận lưới / Voxel / Entity, culling, pathfinding, BFS sụp đổ/match)
 ├── [Prefix]PlayerManagement (Quản lý người chơi, khay chứa, đơn vị thao tác, slot multi-player)
 │        ├── Player 1
 │        └── Player 2,...
 ├── [Prefix]<MetaFeature>Management (Meta gameplay: Đảo Sandbox, Nuôi pet, Nhiệm vụ, Đấu trường, Wave phòng thủ)
 ├── [Prefix]BoosterManagement (Quản lý 3-5 loại Bổ trợ / Boosters trong gameplay)
 ├── [Prefix]DataConfig (Lưu trữ bền vững DTNLiveData<T> cho Level, Coins, Hearts, Inventory, Item counts)
 ├── [Prefix]SoundManagement (Quản lý SFX/BGM, pitch variation ASMR, haptics, kế thừa DTNSoundManagement)
 ├── [Prefix]EffectManagement (Object pooling hiệu ứng hạt particle, VFX khói nổ, vỡ vụn, coins bay)
 └── [Prefix]Window (Kế thừa DTNWindow quản lý toàn bộ hệ thống UI Canvas)
      ├── [Prefix]InGameView (HUD: Level, Coins, Booster Buttons, Navigation buttons)
      ├── [Prefix]<Feature>View (UI tính năng Meta: Xây đảo, Shop, BattlePass, Daily Reward, Spin...)
      ├── [Prefix]ResultView (Popup Thắng / Thua, tổng kết sao & tiền thưởng)
      ├── [Prefix]ReviveView (Popup Hồi sinh bằng tiền vàng / xem Rewarded Ads khi thua)
      └── [Prefix]SettingView (Popup Cài đặt bật/tắt âm thanh SFX, nhạc BGM, rung Haptics)
```

---

## 2. QUY CHUẨN CHI TIẾT TỪNG MODULE

### 2.1. Root Controller & Managements
1. **`[Prefix]GameController`:**
   - Là Singleton `MonoBehaviour` duy nhất làm điểm tựa (Anchor) điều phối toàn game: `public static [Prefix]GameController Instance { get; private set; }`.
   - Giữ tham chiếu trực tiếp đến các Sub-Managements con trong Inspector hoặc `Awake()`.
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
4. **`[Prefix]SoundManagement`:**
   - Kế thừa từ `DTNSoundManagement` chuẩn.
   - Hỗ trợ đổi pitch âm thanh khi có chuỗi combo hoặc thao tác liên hoàn (ASMR pitch escalation).
5. **`[Prefix]EffectManagement`:**
   - Áp dụng triệt để Object Pooling cho toàn bộ VFX, Particle Systems, Coin Bay. Tuyệt đối không `Instantiate` / `Destroy` hạt runtime liên tục.

---

### 2.2. Chuẩn UI Layer kế thừa DTN Framework
1. **`[Prefix]Window : DTNWindow`:**
   - Gắn trên Root `Canvas` (`1080x1920`, `matchWidthOrHeight = 0.5f`).
   - Quản lý danh sách `SubViews` và mở popup theo cơ chế Stack an toàn.
2. **Các Màn hình & Popups (`DTNView`):**
   - Mọi view kế thừa `DTNView`.
   - Prefab lưu tại `Assets/Resources/Views/<ClassName>.prefab` với tên file trùng 100% tên class C#.
   - Tuân thủ vòng đời:
     - `Init()`: Gán listener nút bấm `DTNButton.Callback_OnClick`, đăng ký `DTNLiveData.Binding(...)`.
     - `Show()`: Cập nhật dữ liệu động mỗi lần hiển thị.
     - `Hide()`: Dừng tween/animation.
   - Cấm gắn `Canvas (overrideSorting = true)` lên các SubView Prefab con để tránh phá vỡ thứ tự Z-order và tăng SetPass Calls.

---

## 3. QUY TẮC CỐT LÕI VỀ HIỆU NĂNG VÀ C# CONVENTIONS

1. **Zero GC trong `Update()`:**
   - Tuyệt đối không dùng `GameObject.Find`, `GetComponent`, `new List/Array` hay `LINQ` (`Where`, `Select`, `ToList`) trong các vòng lặp `Update()` hoặc `FixedUpdate()`.
   - Sử dụng `TryGetComponent` và cache sẵn component trong `Awake()` / `Init()`.
2. **Cấu trúc Đặt tên (Nomenclature):**
   - Private Fields: `m_VariableName` (hoặc `[SerializeField] private int m_Count;`).
   - Public Properties: `PascalCase` (`public int ItemCount => m_Count;`).
   - Methods: `PascalCase` (`public void StartGame()`).
   - Constants: `c_ConstantName` hoặc `UPPER_SNAKE_CASE`.
   - Text Rendering: Luôn dùng `TextMeshProUGUI`.
