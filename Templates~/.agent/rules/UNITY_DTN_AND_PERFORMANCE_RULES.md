# Unity DTN Framework & High-Performance Game Architecture Rules (`UNITY_DTN_AND_PERFORMANCE_RULES.md`)

> **Status:** Active (`always_on`)  
> **Scope:** Mọi dự án Unity mới và hiện có trong toàn hệ thống Antigravity IDE.  
> **Canonical DTN Base Path:** `C:\Users\ADMIN\.gemini\config\templates\Unity_DTN_Base\Assets\ThirdPartities\DTN`

---

## PHẦN 1: QUY TẮC BẮT BUỘC VỀ HỆ THỐNG `DTN` (CANONICAL DTN FRAMEWORK)

### 1.1. Tự động Khởi tạo Thư mục Cơ bản `DTN` (`Auto-Provisioning`)
- Khi bắt đầu bất kỳ dự án Unity mới nào hoặc khi kiểm tra dự án chưa có `Assets/ThirdPartities/DTN`, Agent **BẮT BUỘC** tự động copy nguyên bản thư mục chuẩn từ:
  `C:\Users\ADMIN\.gemini\config\templates\Unity_DTN_Base\Assets\ThirdPartities\DTN`
  vào:
  `<UnityProjectPath>/Assets/ThirdPartities/DTN`
- **CẤM TUYỆT ĐỐI** tự viết lại từ đầu các hệ thống Window/View Stack, Button Press Tween, LiveData PlayerPrefs, Object Pool, hay Format Số/Ngày tháng khi đã có sẵn trong `DTN`.

### 1.2. Cấm Sửa Đổi / Cấm Phụ Thuộc Ngược trong `Assets/ThirdPartities/DTN` (`Zero Project Coupling`)
- **CẤM TUYỆT ĐỐI** thêm `using <ProjectNamespace>;` hoặc gọi trực tiếp bất kỳ class riêng nào của dự án (như `PACSoundManagement`, `GameDataConfig`, v.v.) vào bên trong các file của `Assets/ThirdPartities/DTN/`.
- Mọi sự mở rộng phải thông qua **Kế thừa (` Inheritance`)** và **`virtual` / `override`** hoặc `Action` delegate tại thư mục script của dự án (`Assets/_Game/Scripts/...`).

### 1.3. Chuẩn Kế Thừa & Vòng Đời UI `DTNUIManagerV2` (`DTNWindow`, `DTNView`, `DTNTabbarView`)
1. **Root Canvas & `DTNWindow`:**
   - Mỗi Scene chứa 1 Root `Canvas` (`1080x1920`, `ScaleWithScreenSize`, `matchWidthOrHeight = 0.5f`).
   - Trên Root `Canvas` gắn:
     - `DTNInitView` (tham chiếu tới `Resources/ViewInfoSystem.asset`).
     - `<Prefix>Window : DTNWindow` (quản lý stack `SubViews`).
2. **Mọi Màn hình & Popup (`DTNView`):**
   - Tất cả màn hình (Home, Shop, Rank, InGame, Pause, Win, Lose, Revive, DailyBonus, Spin, Settings...) **BẮT BUỘC** kế thừa từ `DTNView` (hoặc `DTNTabbarView` / `DTNDailyRewardPopUp` / `DTNPickerWheelPopUp`).
   - Tên file Prefab trong `Resources/Views/<ClassName>.prefab` **PHẢI TRÙNG KHỚP 100%** với tên class C# (`type.Name`) và **BẮT BUỘC phải được đăng ký trong `ViewInfoSystem.asset`** (`ViewName = <ClassName>`, `Address = Views/<ClassName>` hoặc đường dẫn con tương đối sau `Resources/`).
   - **Tự Động Đồng Bộ `ViewInfoSystem` (`DTNViewInfoAutoSync` — `AssetPostprocessor` + Menu `DTN/UI/Sync ViewInfoSystem From Resources/Views`):**
     - **CẤM** cột việc cập nhật `ViewInfoSystem.asset` chung vào code dựng/ghi đè Scene (`SceneBuilder`).
     - Hệ thống sử dụng công cụ đồng bộ độc lập có sẵn trong `DTN/Editor/DTNViewInfoAutoSync.cs` (`AssetPostprocessor` tự động theo dõi thư mục `Resources/Views/` + Menu `DTN/UI/Sync ViewInfoSystem From Resources/Views`).
     - Công cụ này **chỉ đọc danh sách Prefab trong `Resources/Views/` và cập nhật `ViewInfoSystem.asset`**, tuyệt đối **không đụng vào nội dung Prefab hay Scene**, tự động chạy mỗi khi thêm/xóa/đổi tên/di chuyển Prefab UI để không bao giờ xảy ra lỗi `ViewInfo not found`.
   - **Vòng đời chuẩn (`Lifecycle`):**
     - `Initialize()` -> gọi `InitIfNeed()` (chạy `Init()` **đúng 1 lần duy nhất**) -> gọi `Show()`.
     - Trong `Init()`: Gán sự kiện nút bấm (`DTNButton.Callback_OnClick`), đăng ký `DTNLiveData.Binding(...)`, khởi tạo danh sách item tĩnh.
     - Trong `Show()`: Cập nhật trạng thái UI động mỗi lần mở màn hình và gọi `base.Show()`.
     - Trong `Hide()` / `HideImmediate()`: Dừng tween/coroutine tạm thời, khóa click chống bấm đúp và gọi `base.Hide()`.
     - **Điều hướng lùi & Đóng Popup (`Back()` / `Back(DTNView)` / `CloseSelf()`):**
       - `Back()`: Tự động đóng sub-view nằm trên đỉnh stack `_history` (`LastView()`), xóa khỏi `_history` và `_subViews`; nếu không còn sub-view con thì gọi `parentView.Back(this)` hoặc `Hide()`.
       - `CloseSelf()`: Gắn cho nút Close (`X`) của Popup để tự động gọi `parentView.Back(this)` (xóa sạch khỏi stack lịch sử của View cha) hoặc `Hide()`.
     - `OnLanguageChanged(DTNLanguage lang)`: Hàm `virtual` được `DTNView` tự động gọi khi khởi tạo, khi `Show()` và khi đổi ngôn ngữ.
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

### 1.5. Hệ Thống In-App Purchase (`DTNInAppManagement`), Đa Ngôn Ngữ (`DTNLocalization`), Rung (`DTNHapticManagement`) & Tiện Ích UI
1. **Hệ thống Mua Hàng Trong Ứng Dụng (`DTNInAppManagement`, `DTNInApp`, `IAPManager`, `IAPSetting`):**
   - Trong `DTN` đã tích hợp sẵn hệ thống IAP hoàn chỉnh (`Assets/ThirdPartities/DTN/Scripts/Help/DTNInAppManagement.cs` và `Scripts/INAPP/`).
   - Tự động đọc cấu hình SKU đa nền tảng (Android / iOS) từ `Resources/IapSettings.asset` (`IAPSetting`), hỗ trợ sẵn `keyRemoveAds`, `keyStarterPack` và `keysCoinPacks[]`.
   - Lấy giá hiển thị tự động theo vùng Store: `DTNInAppManagement.Instance.GetPrice(skuKey)`.
   - Gọi thanh toán kèm callback & timeout an toàn: `DTNInAppManagement.Instance.InApp(skuKey, (bool success) => { ... })`.
2. **Hệ thống Đa Ngôn Ngữ (`DTNLocalization` & `DTNLanguage` — 14 Ngôn Ngữ):**
   - Hỗ trợ sẵn 14 ngôn ngữ (`English`, `Vietnamese`, `ChineseSimplified`, `ChineseTraditional`, `Spanish`, `Portuguese`, `Russian`, `French`, `German`, `Indonesian`, `Japanese`, `Korean`, `Italian`, `Thai`), tự lưu `PlayerPrefs` và bắn sự kiện `DTNLocalization.OnLanguageChanged`.
   - API chuẩn: `DTNLocalization.SetLanguage(lang)`, `DTNLocalization.NextLanguage()`, `DTNLocalization.PrevLanguage()`, `DTNLocalization.Get(key, fallback)`, và `DTNLocalization.LocalizeHierarchy(transform)`.
3. **Hệ thống Rung Phản Hồi (`DTNHapticManagement` & `Vibration`):**
   - Quản lý trạng thái bật/tắt rung qua `DTNLiveData<bool> isHaptics`, cung cấp hàm `Vibrate()`, `VibrateCustom(milliseconds)` và `ToggleHaptics()`.
4. **Popup Mẫu & Danh Sách Cuộn Có Sẵn:**
   - **Điểm danh & Vòng quay:** Kế thừa hoặc dùng `DTNDailyRewardPopUp` (`DTNDailyRewardManager`) và `DTNPickerWheelPopUp` (`DTNLuckyWheelManager`).
   - **Danh sách cuộn tối ưu:** Dùng `RecycleGridLayoutGroup` (`IDataSource`, `ListItemContent`) và `DTNInnerScrollRect` cho Shop / Bảng xếp hạng nhiều phần tử.
   - **Định dạng Số & Ngày giờ:** Dùng `DTNNumber.FormatMoney(coins)` (`1.5K`, `2M`), `DTNNumber.FormatTime(sec)`, và `DTNDate.GetDayHouseMinSecondString(sec)`.

### 1.6. Chuẩn Ads (`DTNAdAssignment` — Gley + AdMob), UMP Consent Châu Âu (EEA/UK GDPR), Kiểm Tra Mạng (`DTNInternetChecker`), Firebase & Luồng Loading D0 (Mẫu `arrowpuzzle` / `CutieSort`)
1. **Bọc `#if` An Toàn Khi Chưa Import SDK (`Zero Compile Error Before SDK Import`):**
   - Trước khi viết `using Firebase...;`, `using Gley.MobileAds;`, `using GoogleMobileAds...;`, bắt buộc kiểm tra thư mục `Assets/Firebase`, `Assets/Gley`, `Assets/GoogleMobileAds`. Nếu dự án mới chưa import `.unitypackage`, phải bọc bằng `#if FIREBASE_INSTALLED` / `#if GLEY_ADS` / `#if GOOGLE_MOBILE_ADS || GLEY_ADMOB` kèm fallback sạch trong Editor (`onComplete?.Invoke()` cho Ads, `Debug.Log` cho Tracking) để project luôn compile 0 lỗi.
2. **Bắt Buộc Khởi Tạo Sẵn Google UMP Consent Châu Âu (`<Prefix>UmpConsentManager : DTNMono`) Ngay Khi Dựng DTN/Monetization:**
   - **Thứ tự bắt buộc:** Luôn chạy `<Prefix>UmpConsentManager.GatherConsent(...)` (`ConsentInformation.Update` $\rightarrow$ `ConsentForm.LoadAndShowConsentFormIfRequired`) **TRƯỚC** khi gọi `Gley.MobileAds.API.Initialize(...)` ở mọi lần mở app (chỉ chỉ khởi tạo Ads khi `ConsentInformation.CanRequestAds() == true`; tự tương thích không hiện đúp popup với Gley vì `GDPRConsentWasSet()` đã là `Obtained`/`NotRequired`).
   - **Chống treo & An toàn luồng:** Đẩy toàn bộ callback UMP về Main Thread qua queue trong `Update()` và gắn watchdog timeout `8s` (`WaitForSecondsRealtime`) để máy mất mạng không bao giờ bị kẹt Loading; để mặc định `showUmpMockFormInEditor = false` để không cản test Play Mode hàng ngày và hỗ trợ sẵn `enableDebugEeaTest` + `testDeviceHashedIds` + `ResetConsentForDebug`.
   - **Bắt buộc có nút `Privacy Settings` tự ẩn/hiện trong `<Prefix>SettingView`:** Tự hiện khi `PrivacyOptionsRequirementStatus == Required` (EEA/UK/Thụy Sĩ) và ẩn hoàn toàn ở các khu vực khác; bấm vào gọi `ConsentForm.ShowPrivacyOptionsForm(...)` (có khóa App Open Ad trong lúc form mở).
   - **Đồng bộ Firebase Consent Mode v2:** Tự động đọc `IABTCF_PurposeConsents` (Purpose `1, 3, 4, 7`) và gọi `FirebaseAnalytics.SetConsent(...)` (dùng alias `UmpConsentStatus` / `FirebaseConsentStatus` để tránh trùng tên `CS0104`).
3. **Quản lý Quảng cáo (`DTNAdAssignment` / `<Prefix>AdManagement` — Gley Mobile Ads + AdMob) & Chuẩn 2 Biến Tách Bạch (`GameController.TestMode` + `AdManagement.AdsMode`) + Chốt Chặn Build Release:**
   - **Tách Bạch Trách Nhiệm 2 Biến Độc Lập (Giải quyết trọn vẹn mọi tình huống Dev / QA / Quay Video / Release):**
     1. **Trên `<Prefix>GameController` — `bool TestMode` (CHỈ quản lý QA HUD & Cheat Gameplay):**
        - Khai báo `[SerializeField] private bool testMode = false;` (`public bool TestMode => testMode;`, `SetTestMode(bool)`, `OnTestModeChanged`, toggle live trong `OnValidate()` + Editor Menu `<Game>/QA/Test Mode (FPS & Level Picker)`).
        - **KHÔNG tự ý tắt quảng cáo** — chỉ bật/tắt `<Prefix>TestHudOverlay` & `<Prefix>TestLevelPickerView` để tester có thể nhảy thẳng lên Level 11+ mà vẫn test được Ads Test + UMP bình thường.
     2. **Trên `<Prefix>AdManagement` (`DTNAdAssignment`) — `enum DTNAdsMode AdsMode` (3 chế độ rõ ràng, không dùng `bool` nhập nhằng):**
        - `LiveProduction = 0` *(mặc định Release)*: Chạy Ad Units thật + Google UMP thật + `DTNInternetChecker` thật.
        - `TestAds = 1` *(QA Test Ads)*: Bật Test Ad Units của Google/Gley + bật UMP test (`enableDebugEeaTest`) để kiểm tra hiển thị Banner / Interstitial / Rewarded / App Open an toàn trên máy thật mà không lo vi phạm Invalid Traffic.
        - `BypassAllAds = 2` *(Tắt hẳn Ads)*: Tắt sạch UMP / Banner / Interstitial / App Open / No-Internet Auto-Popup và tự trả thưởng Rewarded ngay mà không ảnh hưởng IAP `RemoveAds` (dùng khi code nhanh hoặc quay video store sạch UI với `TestMode = false`).
        - Hỗ trợ `SetAdsMode(DTNAdsMode)`, `OnAdsModeChanged`, toggle live trong `OnValidate()` + cụm Editor Menu `<Game>/Ads Mode/{Live Production, Test Ads, Bypass All Ads}`. `<Prefix>UmpConsentManager`, `<Prefix>InternetChecker`, và `<Prefix>AdModFirebaseLogRevenue` đọc trực tiếp `<Prefix>AdManagement.Instance.AdsMode`.
     3. **FPS Monitor, Cheat Chọn Level & Chuyển Nhanh `AdsMode` Ngay Trên Điện Thoại (`<Prefix>TestHudOverlay` + `<Prefix>TestLevelPickerView`):**
        - Khi `GameController.TestMode == true`, tự động hiển thị trên cả **Home** và **InGame** (gắn trực tiếp dưới `<Prefix>Window` trên cùng Root Canvas, **0 Nested Canvas**, 100% `TextMeshProUGUI` + `DTNButton` + `RectMask2D`):
          - **Live FPS Pill** (zero-GC pre-allocated string lookup `"FPS: 0..120+"`, đổi màu xanh/vàng/đỏ, `raycastTarget = false`).
          - **Nút Cheat `"LV"`** mở popup **`<Prefix>TestLevelPickerView : DTNView`** (`Resources/Views/<Prefix>TestLevelPickerView.prefab`, đồng bộ `ViewInfoSystem.asset`) gồm: ô nhập số Level + `LOAD LEVEL`, bộ nút `-10 / -1 / +1 / +10`, lưới Preset các màn mốc cơ chế/skin, nút tiện ích `WIN NOW`, `GO HOME`, `+1,000 Coins`, `+5 Boosters`, **VÀ 1 hàng nút chuyển nóng `Ads: [LIVE] [TEST] [OFF]`** gọi `<Prefix>AdManagement.Instance.SetAdsMode(...)` giúp tester cài 1 file APK QA duy nhất để test mọi kịch bản.
        - Khi `GameController.TestMode == false`: toàn bộ `<Prefix>TestHudOverlay` ở trạng thái `SetActive(false)` (**0 CPU, 0 Draw Calls, 0 SetPass Calls**).
     4. **Chốt Chặn An Toàn Khi Build Release (`<Prefix>ReleaseBuildGuard : IPreprocessBuildWithReport`):**
        - Tự động chạy khi build bản Release (không bật `Development Build`). Nếu phát hiện `GameController.TestMode == true` **hoặc** `AdManagement.AdsMode != DTNAdsMode.LiveProduction`, bật Popup cảnh báo cho phép **1-click tự động đặt lại về chuẩn Release (`TestMode = false`, `AdsMode = LiveProduction`)** hoặc xác nhận giữ nguyên nếu cố ý build bản QA nội bộ.
   - **Banner:** `ShowBanner()` / `HideBanner()` (`BannerType.Adaptive` ở đáy), tự retry lũy tiến (`12s -> 60s`), tự ẩn vĩnh viễn ngay khi `RemoveAds == true` hoặc `AdsMode == BypassAllAds`.
   - **Interstitial (`ShowLoadingInterstitialAds(where, onComplete)`):** Kiểm đủ 6 chốt (`!HasRemovedAds()` & `AdsMode != BypassAllAds`, `level >= levelShowAds` mặc định `10`, `!IsAnyFullscreenOverlayActive()`, đủ `adInterval` `20–30s` theo UTC chống lệch giờ máy, `API.IsInitialized()`, `IsInterstitialAvailable()`). Nếu thiếu bất kỳ điều kiện nào $\rightarrow$ gọi `onComplete?.Invoke()` ngay (không treo luồng game). Nếu đủ $\rightarrow$ hiện `LoadingAds` `0.25s` chống bấm nhầm rồi mới `ShowInterstitial`.
   - **Rewarded Video (`ShowRewardedVideo(onComplete, onFail, where)`):** Nếu `AdsMode == BypassAllAds` (hoặc `HasRemovedAds()`), trả thưởng `onComplete?.Invoke()` ngay. Ngược lại kiểm tra `DTNInternetChecker.Instance.IsHasInternet()` trước (mất mạng thì bật Popup No-Internet đa ngôn ngữ); nếu quảng cáo chưa kịp nạp xong thì chờ ngắn tối đa `2.5s`. **Tuân thủ tuyệt đối chính sách AdMob: CẤM dùng Interstitial thay thế để trả thưởng Rewarded!**
   - **App Open Ad & Watchdog:** Chỉ hiện khi xuống nền thật $\ge 3\text{s}$ và `AdsMode != BypassAllAds`, chặn khóa App Open `6s` (`_suppressAppOpenUntilRealtime`) ngay sau khi đóng bất kỳ Interstitial / Rewarded / hộp thoại IAP / UMP nào để không bao giờ bị bật chồng 2 quảng cáo liên tiếp. Có watchdog `90s` tự gỡ cờ kẹt.
4. **Kiểm tra Mạng Thông Minh (`DTNInternetChecker`):**
   - Chỉ tự động nhắc Popup mất mạng từ `minLevelForAutoCheck = 11` trở đi (sau giai đoạn tutorial không quảng cáo, và bỏ qua khi `<Prefix>AdManagement.Instance.AdsMode == DTNAdsMode.BypassAllAds`), nhưng luôn kiểm tra ở **mọi Level** ngay khi người chơi bấm nút xem Rewarded Video (trừ khi `BypassAllAds`). Bắn `OnHasInternet` để tự nạp lại Ads khi có mạng lại.
5. **Firebase, Remote Config, Crashlytics, Tracking Queue & ILRD (`DTNFirebaseInit`, `FirebaseManagerAsync`, `EventTrackerController`, `AdModFirebaseLogRevenue`):**
   - `DTNFirebaseInit`: Chạy `CheckAndFixDependenciesAsync` (bọc guard trong Editor nếu chưa có `google-services-desktop.json` để tránh log đỏ) $\rightarrow$ bật `FirebaseAnalytics` ngay trên Main Thread và xả hàng đợi `FirebaseManagerAsync.FlushPendingEvents()` (không đợi Remote Config) $\rightarrow$ bật `Crashlytics` trong `try/catch` riêng $\rightarrow$ nạp `RemoteConfig` (`<game>_ad_interval`, `<game>_level_show_ads`, `<game>_is_review_mode`).
   - `FirebaseManagerAsync`: Có hàng đợi đệm `64` sự kiện cho giai đoạn D0 trước khi Firebase init xong; bắn chuẩn các sự kiện `d0_loading_start`, `d0_loading_complete`, `d0_board_ready`, `level_start`, `level_win` (có chốt chống bắn đúp), `level_fail`, `level_revive`, `level_quit`, `booster_used`, User Property `highest_level`.
   - `AdModFirebaseLogRevenue`: Bắt sự kiện `OnPaid` (`UnityAction<AdValue, ResponseInfo>` dưới `#if GLEY_ADS && GLEY_ADMOB && FIREBASE_INSTALLED`) gửi `ad_impression` (`value = adValue.Value / 1_000_000.0`, `currency`, `ad_source`) về Firebase *(để mặc định `enableClientSideIlrd = false` nếu đã liên kết AdMob $\leftrightarrow$ Firebase trên Console để tránh đếm trùng x2)*.
6. **Luồng Loading Chống Kẹt & Vào Thẳng Bàn Chơi D0 (`<Prefix>LoadingView : DTNView`):**
   - Bọc từng bước `InitFirebase` (`0–25%`) $\rightarrow$ `InitAds` (`25–50%`) $\rightarrow$ `InitGame` (`50–90%`) trong `SafeRun` (`try/catch`) để lỗi mạng/SDK không bao giờ làm đơ thanh Loading.
   - **Lần mở đầu tiên (`First Open`, `HighestLevel <= 1`):** Loading nhanh (`~1.4s`) và **vào thẳng Gameplay Level 1 (`direct_play_lv1`)**; từ lần mở thứ 2 trở đi mới vào `MenuView / HomeView` (`home_menu`).

### 1.7. Chuẩn Bảo Mật & Mã Hóa Tài Sản Game: Level JSON & Spine 2D Vault *(CHỈ KÍCH HOẠT KHI NGƯỜI DÙNG YÊU CẦU — Mẫu `arrowpuzzle`, Skill `unity-asset-encryption`)*
> **Quy tắc kích hoạt (`On-Demand Only`):** Trong quá trình phát triển, thiết kế và tinh chỉnh bình thường, **mặc định luôn sử dụng file Level `.json` thuần** và Spine asset bình thường. **TUYỆT ĐỐI KHÔNG tự ý mã hóa**; chỉ thực hiện chuẩn mã hóa AES-256 + GZip bên dưới **khi người dùng yêu cầu trực tiếp** (thường ở bước đóng gói release).
1. **Nguyên Tắc Chống Trích Xuất APK/AAB (`Zero Plaintext Leakage` — áp dụng khi bật mã hóa):**
   - **Mỗi dự án PHẢI sinh cặp Master Key 32-byte (AES-256) và IV/Seed riêng biệt** — **CẤM** dùng chung key giữa các game. Key phải được obfuscate (mảng `byte[32]` giải XOR runtime hoặc ghép nhiều mảnh) để chống quét `strings` trên `libil2cpp.so`.
   - **CẤM đặt file gốc (`.json` level, `.png`/`.json`/`.atlas.txt` Spine) trong `Resources/` hay `StreamingAssets/`**, và **phải ngắt toàn bộ tham chiếu trực tiếp** tới tài sản gốc trên Scene/Prefab để bản build `.aab`/`.apk` chỉ đóng gói các file `.bytes` đã mã hóa.
   - Giải mã 100% trên RAM (`MemoryStream`), tuyệt đối không ghi file giải mã ra ổ đĩa, và gọi `Resources.UnloadAsset(...)` ngay sau khi đọc xong `TextAsset`.
2. **Mã Hóa Level JSON (`[Prefix]LevelCrypto` + `[Prefix]LevelEncryptTool`):**
   - Pipeline: `Assets/_Game/Levels/level_*.json` $\rightarrow$ **`GZip (Optimal)`** $\rightarrow$ **`AES-256-CBC (PKCS7)`** $\rightarrow$ `Resources/EncryptedLevels/level_XX.bytes`.
   - Runtime tự nhận diện GZip magic (`0x1F 0x8B`), giải mã và nạp vào `LevelDataLoader`. Đi kèm 2 menu Editor: `Encrypt Level JSONs` và `Verify Encrypted Levels` (tự giải mã kiểm chứng 100% file).
3. **Mã Hóa Spine 2D Vault (`[Prefix]SpineCrypto` + `[Prefix]SpineEncryptTool` — Áp dụng khi dự án dùng Spine):**
   - Đóng gói trọn bộ `.json` + `.atlas.txt` + từng trang `.png` + `scale` + `flags` (Additive/Screen) vào container nhị phân `TSP1` (`0x31505354`), nén `GZip` $\rightarrow$ mã hóa `AES-256-CBC` với **IV riêng từng file dẫn xuất từ `SHA-256(seed + entryIndex)`** + **4-byte scrambled salt prefix** $\rightarrow$ `Resources/EncryptedSpines/sp_XXX.bytes` kèm danh mục mã hóa `sp_manifest.bytes` (`TSM1`).
   - **Chống Shader Stripping trên Android/iOS:** Bắt buộc tạo sẵn 3 Material Template trong `Resources/EncryptedSpines/Shaders/` (`SpineBaseTemplate.mat` [`Spine/Sprite/Unlit`, `_StraightAlphaInput = 1`], `SpineAdditiveTemplate.mat`, `SpineScreenTemplate.mat`) và gán serialized reference trong Scene/Manager.
   - Tái dựng `Texture2D` bằng `ImageConversion.LoadImage(tex, pngBytes, markNonReadable: true)` (giải phóng bản sao RAM CPU), dựng `SpineAtlasAsset` + `SkeletonDataAsset` trên RAM và cache trong `_runtimeCache`. Đi kèm 2 menu Editor: `Encrypt Spine Assets` (tự ngắt tham chiếu trực tiếp tới file gốc trong Scene) và `Verify Encrypted Spines`.

---

## PHẦN 2: QUY TẮC TỐI ƯU HIỆU NĂNG & RENDERING UNITY (PERFORMANCE OPTIMIZATION RULES)

Mọi tác vụ xây dựng UI, Gameplay 3D/2D và tối ưu hiệu năng (`SetPass Calls`, `Draw Calls`, `FPS`, `Memory`, chống răng cưa hình ảnh) **BẮT BUỘC** tuân thủ 9 quy tắc kỹ thuật sau:

### Quy tắc P1 — CẤM Gắn Sub-Canvas (`overrideSorting = true`) Lên Prefab `DTNView` Hoặc Từng Icon Lẻ
1. **Không gắn `Canvas (overrideSorting = true)` lên các Prefab `DTNView`:**
   - Hệ thống `DTNWindow` và `DTNTabbarView` điều khiển thứ tự hiển thị (Z-Order) bằng thứ tự anh em trong Hierarchy (`transform.SetAsLastSibling()`).
   - Việc gắn cứng `overrideSorting = true` và `sortingOrder` cố định lên Prefab `DTNView` sẽ **phá vỡ hoàn toàn**:
     - Thứ tự đè lên nhau giữa các Popup khi mở chồng nhau (`ShowSubView`).
     - Chế độ Dual-Mode của `ShopView` / `RankingView` (làm nội dung Tab đè lên cả thanh điều hướng đáy `Content/Down`, hoặc làm Popup chìm dưới màn hình khác).
2. **Không gắn `Canvas` riêng lên từng nút/icon có animation (`Animator` / `DOTween`) trên cùng 1 màn hình:**
   - Mỗi `Canvas` con là một **Batching Barrier** (rào cản gom nhóm). Nếu gắn `Canvas` lên 10–16 icon trên màn hình Home, Unity không thể gộp (batch) các icon cùng `SpriteAtlas` lại với nhau, khiến **SetPass Calls tăng ngược lên** thay vì giảm!
   - Chỉ tách Sub-Canvas (`overrideSorting = false`) khi thực sự cô lập một cụm con độc lập không chồng lấp và phải đo kiểm chứng `SetPass Calls` giảm thực tế.

### Quy tắc P2 — CẤM Viết Gameplay Trên UI Canvas & Ranh Giới Độ Sâu World-Space Gameplay vs. `ScreenSpaceCamera` UI (`SortingOrder Boundary`)
- **CẤM TUYỆT ĐỐI viết Gameplay trên UI Canvas (`RectTransform` / `UnityEngine.UI.Image`):**
  - Toàn bộ bàn chơi (Core Board, Cọc/Ô, Vật phẩm/Hoa/Khối, Nhân vật, Chướng ngại vật, VFX bàn chơi) **BẮT BUỘC** phải dựng trong **World-Space 2D/3D (`Transform` + `SpriteRenderer` / `MeshRenderer` + `Collider2D` / `Collider`, `sortingOrder <= 50`)** nằm dưới `<Prefix>BoardManagement` (con của `<Prefix>GameController`).
  - `RootCanvas` (`sortingOrder >= 100`) chỉ chứa thuần **HUD** (`<Prefix>InGameView`: Header, Coin, Level, Quota, các nút Booster) và các **Popup**.
  - Kể cả khi rebuild 1:1 từ APK gốc mà developer cũ đặt bàn chơi trong UI Canvas, bắt buộc tự động chuyển đổi toàn bộ phần Gameplay sang **World-Space (`SpriteRenderer` / `MeshRenderer`)** dưới `<Prefix>BoardManagement` để tránh Canvas Dirty Rebuild mỗi frame khi vật phẩm di chuyển.
- Trong kiến trúc dùng chung 1 Camera (`Main Camera`) để vẽ cả **World-Space 2D/3D Gameplay** và **Root UI `Canvas` (`RenderMode.ScreenSpaceCamera`)**:
  - Các đối tượng 3D có chữ hoặc hiệu ứng trong suốt (như `TextMeshPro` 3D trên hộp `QueueBox`, `Ice`, ` Wood`, `Carpet`, `Lock`) thường dùng shader `TMP_SDF` (`ZTest = Disabled`, `Sorting Layer = Default`, `sortingOrder = 20..35`).
  - Do đó, **Root UI `Canvas` BẮT BUỘC phải đặt `sortingOrder >= 100`** (mặc định `100`), và mọi thành phần UI con phải thừa hưởng `sortingOrder = 100` của Root Canvas.
  - **CẤM** hạ `sortingOrder` của bất kỳ lớp UI nào xuống `<= 35`, nếu không chữ số 3D trên các khối hộp sẽ vẽ đè xuyên lên trên nút bấm UI!

### Quy tắc P3 — Bắt Buộc Đóng Gói `SpriteAtlasV2` Chống Răng Cưa Ở Cấp Thư Mục (`Folder-Level Anti-Jaggy SpriteAtlasV2`)
- Luôn bật `EditorSettings.spritePackerMode = SpritePackerMode.SpriteAtlasV2` và dùng định dạng chuẩn **`.spriteatlasv2`** (`SpriteAtlasAsset.Save` + `SpriteAtlasImporter`, xóa file `.spriteatlas` V1 cũ nếu có).
- Đóng gói các thư mục Sprite UI / Gameplay / Effects (`maxTextureSize = 2048`), loại trừ ảnh nền quá lớn (`area > 300,000 px` hoặc `maxSide > 1024px`) để atlas luôn gọn và sắc nét:
  - **Packing Settings:** `padding = 8` (an toàn cho MipMaps không bị bleeding viền), `blockOffset = 1`, `enableRotation = false`, `enableTightPacking = false` (bảo vệ 100% khung 9-slice `m_Border`), **`enableAlphaDilation = true`** (khử viền răng cưa/viền đen quanh biên alpha).
  - **Texture Settings:** `readable = false`, **`generateMipMaps = true`**, `sRGB = true`, **`filterMode = FilterMode.Trilinear`**, **`anisoLevel = 4`**.
  - **Platform Settings (`Default`, `Android`, `iPhone`):** `maxTextureSize = 2048`, **`textureCompression = CompressedHQ`**, **`compressionQuality = 100`**, `crunchedCompression = false`, Android/iOS format = **`TextureImporterFormat.ASTC_4x4`** (tuyệt đối không nén atlas UI/Gameplay bằng `ASTC_6x6` Quality 50 gây răng cưa).
- Giải pháp này giúp giảm mạnh `SetPass Calls` về chỉ còn 1–2 pass mà **không cần thay đổi Hierarchy của bất kỳ Prefab nào**, đồng thời giúp mọi sprite thu nhỏ đều mịn sắc nét trên mobile.

### Quy tắc P4 — Bắt Buộc Dùng `TextMeshPro` (Auto Size `36–72`, Khung `80%` Trong Button/BG) & Chống Phân Mảnh Trang Font (`Single-Page ASCII Pre-Population`)
- **Bắt buộc sử dụng `TextMeshPro` cho toàn bộ Text trong game (UI & World-Space):**
  - **100% Text trên UI Canvas (`HUD`, `Popups`, `Buttons`, `Labels`)** **BẮT BUỘC** dùng **`TextMeshProUGUI`** (`TMPro.TextMeshProUGUI`).
  - **100% Text trong World-Space 2D/3D (khối hộp, cọc, nhãn vật phẩm, floating text)** **BẮT BUỘC** dùng **`TextMeshPro`** (`TMPro.TextMeshPro` / `TMP_Text`, `sortingOrder <= 50`).
  - **CẤM TUYỆT ĐỐI** sử dụng Unity Legacy `UnityEngine.UI.Text` hoặc Legacy 3D `TextMesh` trong mọi Prefab, Scene, Editor Builder hoặc script C#.
- **Chuẩn Auto Size (`36–72`), Tỷ Lệ Khung `RectTransform` (`80%` Width × `80%` Height) Trên Button / BG & Tiêu Đề Viết IN HOA (`UPPERCASE`):**
  - Mọi `TextMeshProUGUI` trên UI **BẮT BUỘC** bật chế độ Auto Size trong khoảng **`36` đến `72`** (`enableAutoSizing = true`, `fontSizeMin = 36f`, `fontSizeMax = 72f`) để chữ luôn cân đối, không bị tràn khung khi dịch đa ngôn ngữ (14 thứ tiếng `DTNLocalization`).
  - Mọi `TextMeshProUGUI` nằm bên trong **Button** (`Face` / Button Root) hoặc trên **BG / Banner / Pill / Badge** **BẮT BUỘC** có kích thước `Width = 80%` và `Height = 80%` so với vật chứa cha (`anchorMin = new Vector2(0.10f, 0.10f)`, `anchorMax = new Vector2(0.90f, 0.90f)`, `offsetMin = Vector2.zero`, `offsetMax = Vector2.zero`, `pivot = (0.5f, 0.5f)`), giúp chừa lề an toàn `10%` đều 4 phía và tự động co giãn chuẩn theo 9-slice.
  - **Mọi tiêu đề UI (`Title` của Popup, Screen Header, Banner, Ribbon, Section Title)** **BẮT BUỘC hiển thị chữ IN HOA (`UPPERCASE`)**: đặt chuỗi gốc in hoa (VD: `SETTINGS`, `SHOP`, `VICTORY`, `REVIVE`, `DAILY REWARD`) và bật **`fontStyle |= FontStyles.UpperCase`** trên `TextMeshProUGUI` để tự động đồng bộ in hoa trên toàn bộ 14 ngôn ngữ (`DTNLocalization`).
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

### Quy tắc P8 — CẤM Quét Scene (`FindAnyObjectByType` / `FindObjectOfType` / `GameObject.Find`) Trong Runtime Gameplay & Singleton Getter
1. **CẤM TUYỆT ĐỐI** viết getter tĩnh dạng `public static <Prefix>Window Instance => FindAnyObjectByType<<Prefix>Window>();` hoặc gọi `FindAnyObjectByType`, `FindFirstObjectByType`, `FindObjectOfType`, `GameObject.Find` bên trong các hàm gameplay, VFX, booster, hoặc để tìm các màn hình `DTNView` (như `FindAnyObjectByType<<Prefix>InGameView>()`).
2. **Lý do kỹ thuật:** Quét toàn bộ Scene tốn `O(N)` CPU ngay lúc nhiều vật thể Pooled đang hoạt động, có nguy cơ bốc nhầm bản sao (`Any`), và **luôn trả về `null`** nếu `DTNView` đang `Hide()` (`SetActive(false)`) hoặc chưa được `DTNInitView` sinh ra.
3. **Chuẩn thay thế `O(1)`:**
   - Gán `Instance = this;` trong `Awake()` cho `<Prefix>GameController` và `<Prefix>Window`.
   - Lấy Sub-Managements qua `<Prefix>GameController.Instance` (`[SerializeField]` + fallback `GetComponentInChildren<T>(true)` 1 lần trong `Awake()`).
   - Truy xuất `DTNView` qua `<Prefix>Window.Instance.GetLoadedSubView<T>()` (duyệt `_subViews` của `DTNWindow` hoặc biến cache trên `Window`), hoặc dùng **`C# event / Action`** và **`DTNLiveData<T>`** để tách rời hoàn toàn Gameplay với UI.
   - Chỉ cho phép dùng `FindAnyObjectByType` trong `#if UNITY_EDITOR` builders hoặc fallback 1 lần duy nhất trong `Awake()` cho object ngoài cây cha-con.

### Quy tắc P9 — Chuẩn Nén Ảnh Chống Răng Cưa & 4× MSAA Cho Game Mobile 2D / Spine (`Anti-Jaggy Mobile Compression Standard`)
Áp dụng mặc định cho mọi dự án Unity 2D / Spine / UI để hình ảnh trên Android & iOS luôn mịn mượt, không bị răng cưa viền, đồng thời không bị phình dung lượng APK/VRAM do Android rơi về RGBA32 không nén:

| Hạng mục | Cấu hình bắt buộc (Chuẩn `RopeSort_ThanhDev` / `CutieSort`) | Lý do kỹ thuật |
| :--- | :--- | :--- |
| **URP Asset (`UniversalRP.asset`)** | `m_MSAA = 4`, `m_RenderScale = 1`, `m_UseFastSRGBLinearConversion = 0` | Bật 4× MSAA phần cứng khử răng cưa mép hình học/Spine mesh |
| **QualitySettings (Đủ mọi mức `Very Low..Ultra`)** | `antiAliasing = 4`, `anisotropicTextures = 1` (`Enable`), `globalTextureMipmapLimit = 0`, Camera `allowMSAA = true` | Đảm bảo mọi thiết bị giữ nguyên full-res và 4× MSAA + lọc Anisotropic |
| **Standalone Sprites (`POT` — kích thước lũy thừa 2)** | `sRGB = true`, `alphaIsTransparency = true`, `mipmapEnabled = true`, `mipmapFilter = BoxFilter`, `mipMapBias = -0.35f`, `filterMode = Trilinear`, `anisoLevel = 4`, `maxTextureSize = 2048`, `CompressedHQ (100)`, `crunchedCompression = false` | POT nén chuẩn ASTC có MipMaps + Trilinear giúp thu nhỏ không bị răng cưa/nhấp nháy |
| **Standalone Sprites (`NPOT` — không phải lũy thừa 2)** | `mipmapEnabled = false`, `filterMode = Bilinear`, `anisoLevel = 1`, `maxTextureSize = 2048`, `CompressedHQ (100)` | **BẮT BUỘC tắt MipMaps trên NPOT đứng lẻ**, vì Unity Android tự fallback NPOT+MipMaps về RGBA32 không nén (phình 5–12× VRAM!). Các sprite nhỏ/vừa sẽ có POT MipMaps tự động khi đóng vào `SpriteAtlasV2` (P3) |
| **Android & iOS Format cho Sprites** | **`ASTC_4x4` (`CompressedHQ`, `Quality = 100`, `max = 2048`)** cho toàn bộ Gameplay, UI, Icons, Buttons, Popups, VFX; chỉ dùng **`ASTC_6x6` (`Quality = 100`)** cho ảnh nền lớn full-screen / sàn / glow mềm | **CẤM** nén đồng loạt UI/Gameplay/Spine bằng `ASTC_6x6 (Quality 50)` gây nhòe khối và răng cưa viền tối |
| **Spine Atlas & Modular Character Sheets** | Scale NPOT sang POT (`npotScale = ToNearest` nếu `maxDim <= lowerPot * 1.15f`, ngược lại `ToLarger`), `textureType = Default`, `sRGB = true`, `mipmapEnabled = true`, `mipmapFilter = BoxFilter`, `mipMapBias = -0.35f`, `filterMode = Trilinear`, `anisoLevel = 4`, `maxTextureSize = 2048`, `CompressedHQ (100)`, Android/iOS **`ASTC_4x4 (Quality 100)`** | Đảm bảo nhân vật Spine thu nhỏ (ví dụ scale `0.45–0.7`) có viền nét siêu mịn nhờ POT Box MipMaps + ASTC 4×4, không rơi về RGBA32 |
| **Quy tắc Alpha Spine (PMA vs Straight-Alpha)** | Kiểm tra shader thực tế của dự án trước khi import: giữ **`alphaIsTransparency = false`** nếu Spine dùng **PMA (`_StraightAlphaInput = 0`)**, giữ **`alphaIsTransparency = true`** nếu Spine dùng **Straight-Alpha (`_StraightAlphaInput = 1`)** | Tuyệt đối không tự ý đảo ngược cờ PMA/Straight-Alpha để tránh viền đen hoặc viền trắng quanh nhân vật |
