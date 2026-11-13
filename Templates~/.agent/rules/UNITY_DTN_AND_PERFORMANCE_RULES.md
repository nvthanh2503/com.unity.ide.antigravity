# Unity DTN Framework & High-Performance Game Architecture Rules (`UNITY_DTN_AND_PERFORMANCE_RULES.md`)

> **Status:** Active (`always_on`)  
> **Scope:** Mọi dự án Unity sử dụng framework DTN và hệ thống UI/Performance Antigravity.  

---

## PHẦN 1: QUY TẮC BẮT BUỘC VỀ HỆ THỐNG `DTN` (CANONICAL DTN FRAMEWORK)

### 1.1. Khởi tạo Thư mục Cơ bản `DTN`
- Khi dự án sử dụng `Assets/ThirdPartities/DTN`, tuân thủ cấu trúc chuẩn của framework DTN.
- **CẤM TUYỆT ĐỐI** tự viết lại từ đầu các hệ thống Window/View Stack, Button Press Tween, LiveData PlayerPrefs, Object Pool, hay Format Số/Ngày tháng khi đã có sẵn trong `DTN`.

### 1.2. Cấm Sửa Đổi / Cấm Phụ Thuộc Ngược trong `Assets/ThirdPartities/DTN` (`Zero Project Coupling`)
- **CẤM TUYỆT ĐỐI** thêm `using <ProjectNamespace>;` hoặc gọi trực tiếp bất kỳ class riêng nào của dự án (như `PACSoundManagement`, `GameDataConfig`, v.v.) vào bên trong các file của `Assets/ThirdPartities/DTN/`.
- Mọi sự mở rộng phải thông qua **Kế thừa (` Inheritance`)** và **`virtual` / `override`** hoặc `Action` delegate tại thư mục script của dự án (`Assets/_Game/Scripts/...`).

### 1.3. Chuẩn Kế Thừa & Vòng Đời UI `DTNIManagerV2` (`DTNWindow`, `DTNView`, `DTNTabbarView`)
1. **Root Canvas & `DTNWindow`:**
   - Mỗi Scene chứa 1 Root `Canvas` (`1080x1920`, `ScaleWithScreenSize`, `matchWidthOrHeight = 0.5f`).
   - Trên Root `Canvas` gắn:
     - `DTNInitView` (tham chiếu tới `Resources/ViewInfoSystem.asset`).
     - `<Prefix>Window : DTNWindow` (quản lý stack `SubViews`).
2. **Mọi Màn hình & Popup (`DTNView`):**
   - Tất cả màn hình (Home, Shop, Rank, InGame, Pause, Win, Lose, Revive, DailyBonus, Spin, Settings...) **BẮT BUỘC** kế thừa từ `DTNView` (hoặc `DTNTabbarView` / `DTNDailyRewardPopUp` / `DTNPickerWheelPopUp`).
   - Tên file Prefab trong `Resources/Views/<ClassName>.prefab` **PHẢI TRÙNG KHỚP 100%** với tên class C# (`type.Name`) và được đăng ký trong `ViewInfoSystem.asset`.
   - **Vòng đời chuẩn (`Lifecycle`):**
     - `Initialize()` -> gọi `InitIfNeed()` (chạy `Init()` **đúng 1 lần duy nhất**) -> gọi `Show()`.
     - Trong `Init()`: Gán sự kiện nút bấm (`DTNButton.Callback_OnClick`), đăng ký `DTNLiveData.Binding(...)`, khởi tạo danh sách item tĩnh.
     - Trong `Show()`: Cập nhật trạng thái UI động mỗi lần mở màn hình và gọi `base.Show()`.
     - Trong `Hide()`: Dừng tween/coroutine tạm thời và gọi `base.Hide()`.
     - Để đóng Popup từ nút Close/Back: Gọi `Hide()` hoặc `Back()`.
     - **CẤM** gọi `Show()` bên trong `Awake()` của `DTNView` (vì sẽ chạy trước khi `InitIfNeed()` kịp khởi tạo dữ liệu).
3. **Thanh Điều Hướng Đáy (`DTNTabbarView`) & Dual-Mode Views:**
   - Màn hình chính có thanh điều hướng đáy phải kế thừa `DTNTabbarView` (`<Prefix>MenuView : DTNTabbarView`).
   - Các tab con (`Shop`, `Home`, `Rank`) được khởi tạo qua `DTNInitView._instance.Init<T>(tabContainer)` vào trong `Content/TapBarContent`, đưa vào `TabbarItems`, và luôn gọi `downBar.SetAsLastSibling()` để thanh điều hướng đáy nằm trên nội dung tab.
   - **Quy tắc Dual-Mode View** (View vừa làm Tab trong `TapBarContent`, vừa mở làm Popup độc lập qua `window.ShowSubView(view)`):
     - Trong `Show()`: Kiểm tra `bool insideTabbar = transform.parent != null && transform.parent.name == "TapBarContent";`. Nếu `insideTabbar == true`, lưu `_tabbarParent = transform.parent` và ẩn nút Close (`X`). Nếu `insideTabbar == false`, hiện nút Close (`X`) và gọi `transform.SetAsLastSibling()`.
     - Trong `Hide()`: Nếu `_tabbarParent != null && transform.parent != _tabbarParent`, gắn trả View về lại `_tabbarParent` (`transform.SetParent(_tabbarParent, false)`) để không làm mất Tab của `MenuView`.

### 1.4. Chuẩn Dữ Liệu Phản Ứng (`DTNLiveData<T>`), Nút Bấm (`DTNButton`) & Âm Thanh (`DTNSoundManagement`)
1. **`DTNLiveData<T>` Binding / UnBinding An Toàn:**
   - Khai báo tập trung mọi dữ liệu lưu trữ (`Coins`, `Level`, `Hearts`, `Boosters`, `Sound`, `Music`, `Haptic`) bằng `DTNLiveData<T>.Create(key, defaultValue)`.
   - **CẤM TUYỆT ĐỐI** truyền biểu thức lambda ẩn danh trực tiếp vào cả `Binding((x) => ...)` và `UnBinding((x) => ...)` (vì 2 lambda ẩn danh là 2 đối tượng delegate khác nhau nên `UnBinding` sẽ thất bại và gây rò rỉ bộ nhớ / `MissingReferenceException`).
   - **BẮT BUỘC** dùng hàm có tên (`private void OnCoinsChanged(int val)`) hoặc lưu biến `Action<T>` để `UnBinding` trong `this.destroyEvent += () => ...`.
2. **`DTNButton` & `DTNHomeButton`:**
   - Mọi nút bấm trong UI phải gắn `DTNButton` (hoặc `DTNHomeButton` cho nút tab đáy) và gán `btn.Callback_OnClick = ...` thay vì `GetComponent<Button>().onClick.AddListener(...)`.
   - Với nút có cấu trúc 3D 2 lớp (`BevelBase` cố định ở dưới + `Face` ở trên), đặt tên con đúng chuẩn `BevelBase` và `Face` để `DTNButton` tự động kích hoạt hiệu ứng nhấn lún mặt nút 3D chuẩn xác.
3. **`DTNSoundManagement`:**
   - Class âm thanh của dự án kế thừa từ `DTNSoundManagement`, gán `DTNSoundManagement.Instance = this;` trong `Awake()`, và `override void PlayButton()` cùng `override void PlaySound(string soundName, float pitch = 1f)`.
4. **`DTNMoveCoinBase` & Hệ Thống Object Pooling Chuẩn (`DTNPoolingGameManager` / `IDTNPoolable`):**
   - **CẤM TUYỆT ĐỐI** tự viết lại `Queue<GameObject>` hoặc `List<GameObject>` rời rạc ở từng script trong dự án mới, và **CẤM** gọi `Instantiate` / `Destroy` lặp lại trong `Update` hoặc trong lúc chơi (cho đạn, kiến, khối 3D, hạt nổ, popup text, đồng xu bay).
   - **BẮT BUỘC** sử dụng hệ thống Pooling có sẵn trong `DTN` (`Assets/ThirdPartities/DTN/Scripts/Help/PoolingObjects/`):
     - Với Prefab có sẵn: Gọi `DTNPoolingGameManager.Instance.Prewarm(prefab, count)` khi load màn, lấy ra bằng `SpawnPooled<T>(prefab, pos, rot, parent)` (hoặc `DTNPoolingGameManager.Instance.Spawn<T>(...)`) và thu hồi bằng `DespawnPooled(obj, delay)` / `ReturnSelfToPool(delay)` / `DTNPoolingGameManager.Instance.DespawnAllActive()`.
     - Với đối tượng sinh bằng code (`new GameObject()`): Gọi `DTNPoolingGameManager.Instance.SpawnByKey<T>(poolKey, factoryFunc, parent)`.
     - Với đối tượng UI (`RectTransform`): Khi gọi `Despawn(uiObj, delay, reparentToPoolRoot: false)`, luôn giữ `reparentToPoolRoot = false` để không kích hoạt tính toán lại Hierarchy của Canvas.
     - Cài đặt interface `IDTNPoolable` (`OnSpawnFromPool()` / `OnReturnToPool()`) trên các class con kế thừa `DTNMono` để tự động reset trạng thái và `DOKill()` khi tái sử dụng.
   - Hiệu ứng bay tiền/vật phẩm về thanh HUD phải kế thừa hoặc dùng `DTNMoveCoinBase`, bắt buộc dùng `GetTargetBaseScale(targetTr)` để giữ nguyên `localScale` thiết kế của icon đích (ví dụ `0.50f` với icon `150x150`) và dùng `DOLocalRotate` để không làm méo mặt đồng xu trên Canvas nghiêng.

---

## PHẦN 2: QUY TẮC TỐI ƯU HIỆU NĂNG & RENDERING UNITY (PERFORMANCE OPTIMIZATION RULES)

Mọi tác vụ xây dựng UI, Gameplay 3D/2D và tối ưu hiệu năng (`SetPass Calls`, `Draw Calls`, `FPS`, `Memory`) **BẮT BUỘC** tuân thủ 7 quy tắc kỹ thuật sau:

### Quy tắc P1 — CẤM Gắn Sub-Canvas (`overrideSorting = true`) Lên Prefab `DTNView` Hoặc Từng Icon Lẻ
1. **Không gắn `Canvas (overrideSorting = true)` lên các Prefab `DTNView`:**
   - Hệ thống `DTNWindow` và `DTNTabbarView` điều khiển thứ tự hiển thị (Z-Order) bằng thứ tự anh em trong Hierarchy (`transform.SetAsLastSibling()`).
   - Việc gắn cứng `overrideSorting = true` và `sortingOrder` cố định lên Prefab `DTNView` sẽ **phá vỡ hoàn toàn**:
     - Thứ tự đè lên nhau giữa các Popup khi mở chồng nhau (`ShowSubView`).
     - Chế độ Dual-Mode của `ShopView` / `RankingView` (làm nội dung Tab đè lên cả thanh điều hướng đáy `Content/Down`, hoặc làm Popup chìm dưới màn hình khác).
2. **Không gắn `Canvas` riêng lên từng nút/icon có animation (`Animator` / `DOTween`) trên cùng 1 màn hình:**
   - Mỗi `Canvas` con là một **Batching Barrier** (rào cản gom nhóm). Nếu gắn `Canvas` lên 10–16 icon trên màn hình Home, Unity không thể gộp (batch) các icon cùng `SpriteAtlas` lại với nhau, khiến **SetPass Calls tăng ngược lên** thay vì giảm!
   - Chỉ tách Sub-Canvas (`overrideSorting = false`) khi thực sự cô lập một cụm con độc lập không chồng lấp và phải đo kiểm chứng `SetPass Calls` giảm thực tế.

### Quy tắc P2 — Ranh Giới Độ Sâu 3D Gameplay vs. `ScreenSpaceCamera` UI (`SortingOrder Boundary`)
- Trong kiến trúc dùng chung 1 Camera (`Main Camera`) để vẽ cả **3D Gameplay** và **Root UI `Canvas` (`RenderMode.ScreenSpaceCamera`)**:
  - Các đối tượng 3D có chữ hoặc hiệu ứng trong suốt (như `TextMeshPro` 3D trên hộp `QueueBox`, `Ice`, ` Wood`, `Carpet`, `Lock`) thường dùng shader `TMP_SDF` (`ZTest = Disabled`, `Sorting Layer = Default`, `sortingOrder = 20..35`).
  - Do đó, **Root UI `Canvas` BẮT BUỘC phải đặt `sortingOrder >= 100`** (mặc định `100`), và mọi thành phần UI con phải thừa hưởng `sortingOrder = 100` của Root Canvas.
  - **CẤM** hạ `sortingOrder` của bất kỳ lớp UI nào xuống `<= 35`, nếu không chữ số 3D trên các khối hộp sẽ vẽ đè xuyên lên trên nút bấm UI!

### Quy tắc P3 — Bắt Buộc Đóng Gói `SpriteAtlas` Ở Cấp Thư Mục (`Folder-Level SpriteAtlas`)
- Luôn bật `EditorSettings.spritePackerMode = SpritePackerMode.SpriteAtlasV2`.
- Đóng gói toàn bộ thư mục Sprite UI (`Assets/.../UI`) vào `SpriteAtlas` (`maxTextureSize = 2048`, `padding = 4`, `enableRotation = false`, `enableTightPacking = false` để bảo vệ 100% các khung 9-slice `m_Border`).
- Giải pháp này giúp giảm mạnh `SetPass Calls` của toàn bộ Image UI về chỉ còn 1–2 pass mà **không cần thay đổi Hierarchy của bất kỳ Prefab nào**.

### Quy tắc P4 — Chống Phân Mảnh Trang Font `TextMeshPro` (`Single-Page ASCII Pre-Population`)
- **Nguyên nhân gốc rễ gây nổ `SetPass Calls` ở UI & 3D Text:**
  - Khi dùng font `TMP_FontAsset` chế độ `Dynamic` với kích thước trang nhỏ (`1024x1024`) và nạp nhiều ngôn ngữ (Trung, Nhật, Hàn, Thái, Việt), các ký tự chữ số `0-9`, dấu `$ % . : + -` và chữ cái `A-Z a-z` bị rải rác sang nhiều trang Atlas (`Atlas Page 0, 1, 2, 3, 4, 5`).
  - Hậu quả: Chỉ một chuỗi ngắn như `"$5.99"`, `"15m 28s"`, `"1.65K"` hay số `"26"` trên khối 3D bị tách thành 2–3 `TMP SubMeshUI` / `TMP SubMesh` (mỗi SubMesh dùng 1 Material của 1 trang Atlas khác nhau), làm nhân đôi/nhân ba `SetPass Calls`!
- **Quy tắc bắt buộc khi cấu hình `TMP_FontAsset` chính:**
  1. Đặt kích thước Atlas của Font chính tối thiểu `2048x2048`.
  2. **Pre-populate (nạp trước) toàn bộ 95 ký tự ASCII chuẩn (`U+0020` đến `U+007E`: gồm `0-9`, `A-Z`, `a-z`, `$ % + - . , : / ! ? ( )`) vào ngay `Atlas Page 0`** trước khi nạp bất kỳ ký tự CJK/đa ngôn ngữ nào.
  3. Đưa các bộ ký tự ngôn ngữ tượng hình (Trung, Nhật, Hàn, Thái) sang các `Fallback Font Assets` (`fallbackFontAssetTable`) để 100% nhãn số, tiền tệ, đồng hồ đếm ngược và chữ tiếng Anh luôn vẽ gọn trong **1 trang Atlas duy nhất (`0 TMP SubMeshUI`)**.

### Quy tắc P5 — Ưu Tiên `RectMask2D` Thay Vì `Mask` (Stencil) Cho `ScrollRect`
- Với mọi khung cuộn hình chữ nhật (`ScrollRect` trong Shop, Bảng xếp hạng, Kho đồ), **BẮT BUỘC** dùng `RectMask2D` thay cho `Mask` + `Image` (trừ khi bắt buộc cắt theo hình tròn/bo góc đặc biệt).
- `Mask` dùng Stencil Buffer tốn thêm 2 `SetPass Calls` (1 pass mở Stencil + 1 pass đóng Stencil) và ngăn cản batching với bên ngoài; `RectMask2D` cắt bằng tọa độ phẳng với **0 tốn kém SetPass**.

### Quy tắc P6 — An Toàn Xoay (`DOLocalRotate`) & Tỷ Lệ (`baseScale`) Trên Canvas Nghiêng
1. Khi `Canvas` đặt ở chế độ `ScreenSpaceCamera` gắn vào Camera nghiêng góc X (ví dụ `rot = (-30, 0, 0)`):
   - **CẤM TUYỆT ĐỐI** dùng `transform.DORotate(...)` hoặc gán `transform.eulerAngles` cho phần tử UI (vì nó xoay theo trục thế giới làm bẹt/méo hình ảnh UI trong không gian 3D).
   - **BẮT BUỘC** dùng `transform.DOLocalRotate(...)` và `transform.localEulerAngles`.
2. Khi làm hiệu ứng phóng/thu (`DOScale`) cho nút bấm hoặc icon đích (như icon đồng xu trên thanh HUD):
   - **CẤM** trả về `Vector3.one` cố định.
   - **BẮT BUỘC** lưu `baseScale = target.localScale` ban đầu và nhân tỷ lệ tương đối (`baseScale * 1.15f` -> trả về `baseScale`).

### Quy tắc P7 — Bắt Buộc Đo Kiểm Chứng Số Liệu Trước/Sau & Chụp Ảnh Màn Hình (`Benchmark & Visual Proof`)
- Mọi thay đổi tối ưu hiệu năng (`SetPass Calls`, `Draw Calls`, `SRP Batcher`) **BẮT BUỘC** phải:
  1. Ghi lại bảng so sánh **Trước và Sau (Before vs. After)** gồm: `FPS`, `SetPass Calls`, `Draw Calls`, `SRP Batcher`, `Non-SRP Compatible`, `Triangles`, `Vertices` trên tất cả các màn hình chính (Home, Shop, Rank, DailyBonus, Spin, InGame, Pause).
  2. Chụp ảnh màn hình thực tế trong Play Mode để kiểm tra trực quan **0 lỗi đè lớp (Z-Order), 0 lỗi mất chữ, 0 lỗi phình/méo icon**.
