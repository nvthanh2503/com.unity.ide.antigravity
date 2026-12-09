---
name: xapk-to-unity-production
description: >-
  End-to-end A-to-Z Clean-Room Reverse Engineering & 1:1 Production Rebuild of
  Android XAPK/APK mobile games (Unity IL2CPP/Mono/Addressables, Cocos Creator,
  Native) into full Unity URP + DTN Framework V2 + World-Space 2D/3D + Spine
  4.x + Particle VFX production projects, verified pixel-by-pixel in Unity Play
  Mode against real phone screenshots via ADB. Activate whenever the user wants
  to reverse engineer, port, or rebuild an Android XAPK/APK game into Unity
  from A to Z.
---

# XAPK-to-Unity Production Rebuild Skill (A–Z Pipeline)

When activated, execute the complete **7-Stage Clean-Room XAPK/APK -> Unity URP + DTN Framework V2 Production Pipeline** without cutting corners, placeholders, screenshot crops, or God-Classes.

Always load and enforce alongside this skill:
- `C:\Users\ADMIN\.gemini\config\rules\unity-csharp.md`
- `C:\Users\ADMIN\.gemini\config\rules\UNITY_DTN_AND_PERFORMANCE_RULES.md`
- `C:\Users\ADMIN\.gemini\config\rules\STUDIO_GOVERNANCE_RULES.md`
- `C:\Users\ADMIN\.gemini\config\skills\unity-dtn-framework-and-performance\SKILL.md`
- `C:\Users\ADMIN\.gemini\config\skills\unity-ads-iap-firebase-tracking\SKILL.md`

---

## 🚨 6 LUẬT BẤT KHẢ XÂM PHẠM (IRON LAWS)

1. **TUYỆT ĐỐI CẤM cắt ảnh từ Screenshot điện thoại (`0` `ref_crops/`) để làm UI hay Game Object:**
   - Ảnh chụp màn hình điện thoại (`references/phone_refs/` kéo qua ADB) **CHỈ** dùng làm bằng chứng đối chiếu trực quan 1:1 (visual diff).
   - Mọi màn hình, popup, nút bấm, khung, thanh tiến trình, icon, vật phẩm, nhân vật 2D/3D, Spine, VFX, âm thanh **PHẢI** được lắp ghép từ **100% tài sản gốc trích xuất trong XAPK/APK** (`Texture2D`/`Sprite` giữ nguyên `m_Border` 9-slice, `Mesh`/`FBX`, `Spine` `.json`/`.atlas.txt`/`.png`, `AudioClip`, `Levels` JSON) + cấu trúc **Prefab/Scene Hierarchy** + **bằng chứng địa chỉ `RVA 0x...` trong `libil2cpp.so`**.
2. **Tách Biệt TUYỆT ĐỐI World-Space Gameplay vs. UI Canvas (`CẤM viết Gameplay trên UI`):**
   - **Mặc định TUYỆT ĐỐI KHÔNG dựng Gameplay trên UI Canvas (`RectTransform` / `UnityEngine.UI.Image`).**
   - Kể cả khi source gốc giải mã từ XAPK/APK viết bàn chơi trên UI Canvas, khi rebuild sang Unity **BẮT BUỘC tự động chuyển đổi toàn bộ Gameplay Board, Cọc/Ô lưới, Vật phẩm, Nhân vật, Chướng ngại vật, Đạn và VFX bàn chơi sang World-Space 2D/3D (`Transform` + `SpriteRenderer` / `MeshRenderer` + `Collider2D` / `Collider`, `sortingOrder <= 50`)** đặt làm con trực tiếp dưới `[Prefix]BoardManagement`, giữ nguyên tỷ lệ và vị trí hiển thị 1:1 trên Camera.
   - `RootCanvas` (`ScreenSpaceCamera`, `1080x1920`, `matchWidthOrHeight = 0.5f`, `sortingOrder >= 100`) **CHỈ** chứa thuần **HUD** (`[Prefix]InGameView`) và các **Popups/Menus** (`[Prefix]Window : DTNWindow`).
3. **Chuẩn Kiến Trúc Cây `[Prefix]GameController`, `DTN` V2, Chống God-Class & Quy tắc P8:**
   - **Auto-Provision `DTN`:** Bắt buộc copy nguyên bản `C:\Users\ADMIN\.gemini\config\templates\Unity_DTN_Base\Assets\ThirdPartities\DTN` vào `<UnityProjectPath>/Assets/ThirdPartities/DTN` (**0 sửa đổi / 0 coupling ngược trong `DTN`**).
   - **Cây Hierarchy & Tên Scene:** Root Singleton `[Prefix]GameController` có toàn bộ Sub-Managements là **Child GameObjects trực tiếp** (`transform.parent == GameController.transform`). Đặt tên Scene chuẩn **`<GameName>LoadingScene.unity` (Build Index 0)** và **`<GameName>GameScene.unity` (Build Index 1)** (cấm `SampleScene`, `Main`, `Game`, `Loading`).
   - **Anti-God-Class:** `1 Entity / Obstacle / Blocker / Booster = 1 file .cs riêng` đặt trong `Gameplay/{BoardEntities,PlayerUnits,Boosters}/`; khi Manager (`BoardManagement`, `PlayerManagement`) vượt ngưỡng `~500–600` dòng, bắt buộc tách thành **`partial class`** (`.Grid.cs`, `.View.cs`, `.Mechanics.cs`).
   - **Quy tắc P8 (`Zero Runtime Find*`):** Cấm gọi `FindAnyObjectByType`, `FindFirstObjectByType`, `FindObjectOfType`, `GameObject.Find` ở Runtime Gameplay, VFX, tra cứu View, hoặc property getter `Instance => FindAnyObjectByType<T>()`. Luôn cache `Instance = this;` trong `Awake()`, lấy Sub-Managements qua `GetComponentInChildren<T>(true)` trong `Awake()`, và truy xuất `DTNView` qua `[Prefix]Window.Instance` (`_subViews` cache) hoặc `C# event` / `DTNLiveData<T>`.
   - **100% `TextMeshPro` (`Auto Size 36–72`, Khung `80%` Trong Button/BG, Title IN HOA) & `ViewInfoSystem` Auto-Sync:** Dùng `TextMeshProUGUI` cho 100% UI (`enableAutoSizing = true`, `fontSizeMin = 36f`, `fontSizeMax = 72f`; text bên trong Button hoặc trên BG chiếm `80%` Width × `80%` Height qua `anchorMin = (0.1f, 0.1f)`, `anchorMax = (0.9f, 0.9f)`, `offsetMin = offsetMax = 0`; mọi Title của Popup/Header/Banner/Screen viết chữ IN HOA kèm `fontStyle |= FontStyles.UpperCase`) và `TextMeshPro` cho 100% World-Space 2D/3D (cấm `UI.Text` / `TextMesh`). Đồng bộ `Resources/ViewInfoSystem.asset` độc lập qua `DTN/Editor/DTNViewInfoAutoSync.cs` (`DTN/UI/Sync ViewInfoSystem From Resources/Views`), tuyệt đối không nhồi vào `SceneBuilder`.
4. **Chuẩn Đồ Họa Mobile Sắc Nét (Rule P9), Tỷ Lệ Hình Nền & Bước Lưới Khít 1:1:**
   - Hình nền (`Home Background`, `InGame Background`) giữ nguyên tỷ lệ khung hình gốc (`AspectRatioFitter` / `EnvelopeParent`), cấm kéo giãn méo.
   - Đo chính xác kích thước pixel phủ bì và viền khung (`BORDER_W`, `BORDER_H`) để tính bước lưới vách ngăn chung (`STEP_W = UNIT_W - BORDER_W`, `STEP_H = UNIT_H - BORDER_H`), tuyệt đối không để gấp đôi viền ngăn cách.
   - Bật **4× MSAA** (`UniversalRP.asset` `m_MSAA = 4`, `m_UseFastSRGBLinearConversion = 0`; mọi `QualitySettings` tier `antiAliasing = 4`, `anisotropicTextures = Enable`, `globalTextureMipmapLimit = 0`).
   - Đóng gói Sprite bằng **`.spriteatlasv2`** (`2048x2048`, `padding = 8`, `enableRotation = false`, `enableTightPacking = false`, `enableAlphaDilation = true`, `ASTC_4x4 Quality 100`; loại trừ ảnh quá lớn `area > 300,000 px` hoặc `maxSide > 1024`). Spine Atlas scale POT + Box MipMaps (`bias -0.35`) + Trilinear + Aniso 4× + giữ đúng Alpha Mode gốc (`alphaIsTransparency = false` cho PMA vs `true` cho Straight-Alpha).
   - `TMP_FontAsset` chính kích thước `2048x2048` nạp sẵn toàn bộ 95 ký tự ASCII (`U+0020..U+007E`) vào **Atlas Page 0**, đẩy CJK/Thai sang `fallbackFontAssetTable`. Dùng `RectMask2D` thay Stencil `Mask` cho mọi `ScrollRect` chữ nhật.
5. **Tích Hợp Sẵn 2 Biến Tách Bạch (`GameController.TestMode` + `AdManagement.AdsMode`), Google UMP, Release Guard & Plain JSON Mặc Định:**
   - Luôn scaffold `bool TestMode` trên `[Prefix]GameController` (CHỈ bật/tắt `[Prefix]TestHudOverlay` + `[Prefix]TestLevelPickerView : DTNView`, 0 CPU/Draw Call khi `false`), tách biệt với `DTNAdsMode AdsMode` (`LiveProduction` / `TestAds` / `BypassAllAds`) trên `[Prefix]AdManagement` (kèm hàng nút chuyển nóng `Ads: LIVE | TEST | OFF` trong `TestLevelPickerView` và chốt chặn `[Prefix]ReleaseBuildGuard : IPreprocessBuildWithReport`), cùng `[Prefix]UmpConsentManager`, `DTNInternetChecker`, `DTNInAppManagement`, `DTNFirebaseInit` + `FirebaseManagerAsync` — bọc `#if FIREBASE_INSTALLED` / `#if GLEY_ADS` / `#if GOOGLE_MOBILE_ADS` để **compile 0 lỗi** kể cả khi chưa import `.unitypackage` SDK.
   - **Mặc định giữ Level dạng `.json` thuần** và Spine asset bình thường trong quá trình phát triển/rebuild; chỉ kích hoạt `unity-asset-encryption` khi người dùng yêu cầu trực tiếp.
6. **Đối Chiếu 1:1 Bằng Chứng Thật (Unity Play Mode vs. Phone ADB) & Kỷ Luật Git An Toàn:**
   - Tự kiểm tra thiết bị qua `adb devices`, kéo ảnh tham chiếu thực tế từ `/sdcard/DCIM/Screenshots/` hoặc `/sdcard/Pictures/Screenshots/` về `references/phone_refs/`.
   - Chụp ảnh trực tiếp trong **Unity Play Mode** (qua Unity MCP / Play Mode capture) để đối chiếu pixel-by-pixel với `references/phone_refs/` kèm bảng số liệu Profiler (`FPS`, `SetPass Calls`, `Draw Calls`, `SRP Batcher`).
   - Loại trừ `room-a-reader/`, file `.xapk`/`.apk` gốc và dump binary nặng trong `.gitignore`. **TUYỆT ĐỐI KHÔNG tự ý chạy `git commit` hoặc `git push`** khi chưa được người dùng xác nhận rõ ràng.

---

## 🔄 QUY TRÌNH THỰC THI TỪ A–Z (7 GIAI ĐOẠN)

### Giai đoạn 1: Bóc tách XAPK/APK & Giải mã IL2CPP / Metadata (`room-a-reader/`)
1. Giải nén `.xapk` / `.apk` (bao gồm `base.apk`, `UnityDataAssetPack.apk`, `config.arm64_v8a.apk`, `assets/aa/Android/`, `assets/bin/Data/`) vào `room-a-reader/extracted/`.
2. Trích xuất `libil2cpp.so` + `global-metadata.dat` vào `room-a-reader/unity-il2cpp/`. Dùng MCP `rea` (`rea_apk_inspect`, `rea_decompile`, `rea_constants`, `rea_xrefs`, `rea_strings`) hoặc Il2CppDumper trích xuất `TypeDef`, `MethodDef` (kèm địa chỉ `RVA 0x...`), `FieldDef`, `StringLiteral`.
3. Kiểm tra `adb devices`; nếu có máy thật kết nối, kéo ảnh chụp màn hình tham chiếu mới nhất về `references/phone_refs/`.

### Giai đoạn 2: Trích xuất & Import 100% Assets Gốc sang Unity (`room-b-builder/<GameName>/Assets/_Game/`)
1. Trích xuất toàn bộ tài sản gốc từ AssetBundles / `assets/bin/Data/` (dùng UnityPy / AssetRipper CLI / `rea` script):
   - `Texture2D` & `Sprite` (lưu metadata `m_RD.textureRect`, `m_Pivot`, `m_Border` 9-slice, `pixelsPerUnit`) $\rightarrow$ `Assets/_Game/Sprites/{UI,Gameplay,Backgrounds,Effects}/`.
   - `Mesh` / `FBX` / `Material` / `Shader` properties (nếu game 3D) $\rightarrow$ `Assets/_Game/Models/` & `Materials/`.
   - `Spine` (`.json`, `.atlas.txt`, `.png` — kiểm tra kỹ PMA vs Straight-Alpha) $\rightarrow$ `Assets/_Game/Spine/`.
   - `AudioClip` (`.wav`/`.ogg`/`.mp3`) $\rightarrow$ `Assets/_Game/Audio/{SFX,BGM}/`.
   - `Levels` (`TextAsset` / `ScriptableObject` / `levels_*.bundle`) $\rightarrow$ giải mã xuất thành file **`.json` thuần** tại `Assets/_Game/Resources/Levels/` (hoặc `Assets/_Game/Levels/`).
2. Viết C# Editor Importer (`Assets/Editor/AIStudioBuilders/[Prefix]AssetImportConfigurator.cs`) tự động áp đặt `SpriteMeshType`, `m_Border` 9-slice gốc, `ASTC_4x4 Quality 100`, POT/NPOT MipMaps theo **Rule P9**, và đóng gói `.spriteatlasv2`.

### Giai đoạn 3: Dịch ngược Thuật Toán Lõi, Hằng Số & Layout Prefab (`RVA 0x...`)
1. Dịch ngược các hệ thống chính từ `libil2cpp.so` (ghi chú tên class/method gốc và `RVA 0x...` vào `docs/re/RE_ARCHITECTURE_SPEC.md`):
   - Core Board / Grid / Physics / Pathfinding / BFS-DFS / Match & Combo logic.
   - Level Loader, Difficulty Curve, Win/Lose/Deadlock detection.
   - Toàn bộ Obstacles / Blockers / Gimmicks và danh sách Boosters.
   - Economy (Coins, Rewards, Shop packs, Daily Reward, Spin) và Camera projection (`Orthographic` vs `Perspective`, FOV/OrthoSize, góc nghiêng).
2. Đọc chính xác tọa độ/kích thước từ Prefab/Scene gốc trong bundle (`RectTransform`, `localPosition`, `localScale`, `STEP_W/STEP_H`) và lập bảng quy đổi sang **World-Space 2D/3D** cho toàn bộ Gameplay Board.

### Giai đoạn 4: Khởi Tạo Khung Dự Án Unity Chuẩn `DTN` V2 & Cây `[Prefix]GameController`
1. Copy nguyên bản `Assets/ThirdPartities/DTN` từ `C:\Users\ADMIN\.gemini\config\templates\Unity_DTN_Base\Assets\ThirdPartities\DTN`.
2. Tổ chức thư mục chuẩn dưới `Assets/_Game/Scripts/`:
   - `Core/`: `[Prefix]GameController`, `[Prefix]GameStateManagement`, `[Prefix]CameraManagement`, `[Prefix]DataConfig` (`DTNLiveData<T>`), `[Prefix]SoundManagement : DTNSoundManagement`, `[Prefix]HapticManagement`, `[Prefix]EffectManagement` (`DTNPoolingGameManager`), `[Prefix]UmpConsentManager`, `[Prefix]AdManagement` / `DTNAdAssignment`, `[Prefix]InAppManagement : DTNInAppManagement`, `[Prefix]TrackingManagement` (bọc `#if` compile-safe).
   - `Gameplay/`: `[Prefix]LevelManagement` (`LevelDataLoader`, `LevelProgressTracker`), `[Prefix]BoardManagement` (+ `.Grid.cs`, `.View.cs` partials), `[Prefix]PlayerManagement` (`InputHandler`, Container/Queue/Tray), `[Prefix]BoosterManagement`.
   - `Gameplay/BoardEntities/`, `Gameplay/PlayerUnits/`, `Gameplay/Boosters/`: Mỗi loại đối tượng, chướng ngại vật, đơn vị, bổ trợ là **1 file `.cs` riêng**.
   - `UI/`: `[Prefix]Window : DTNWindow`, `[Prefix]LoadingView`, `[Prefix]MenuView : DTNTabbarView`, `[Prefix]InGameView`, `[Prefix]ResultView`, `[Prefix]ReviveView`, `[Prefix]SettingView`, `[Prefix]TestHudOverlay`, `[Prefix]TestLevelPickerView`, và các `<Feature>View`.
3. Cấu hình `UniversalRP.asset` (`4× MSAA`), `QualitySettings`, và `TMP_FontAsset` (`2048x2048`, nạp sẵn 95 ký tự ASCII lên Page 0 + fallback CJK).

### Giai đoạn 5: Lập Trình Core Gameplay World-Space 1:1 + Object Pooling + Juice/VFX/Audio
1. Dựng toàn bộ Gameplay trong **World-Space 2D/3D** (`sortingOrder <= 50`) dưới `[Prefix]BoardManagement` và `[Prefix]PlayerManagement` với công thức toán học 1:1 từ Giai đoạn 3.
2. Áp dụng 100% **`DTNPoolingGameManager` / `IDTNPoolable`** cho mọi vật thể sinh động (khối, đạn, hạt VFX, đồng xu bay `DTNMoveCoinBase` dùng `DOLocalRotate` + `GetTargetBaseScale`).
3. Tích hợp trọn vẹn Particle VFX (Additive Glow / Burst / Trail), Spine 4.x runtime animations, ASMR combo pitch escalation (`[Prefix]SoundManagement`), và Haptics (`DTNHapticManagement`).
4. Rà soát đảm bảo **0 lời gọi `Find*Object*`** ở Runtime (Quy tắc P8) và **0 file God-Class**.

### Giai đoạn 6: Lắp Ráp Toàn Bộ UI Outgame, Popups & Automated Editor Builders (`Assets/Editor/AIStudioBuilders/`)
1. Viết bộ C# Editor Builders tái lập 100% reproducible:
   - `[MenuItem("<GameName>/1. Configure Sprites, 9-Slice & SpriteAtlas")]`
   - `[MenuItem("<GameName>/2. Build UI Prefabs (Resources/Views)")]` (tạo toàn bộ Prefab `DTNView` khớp 100% tên class, `TextMeshProUGUI`, `DTNButton`/`DTNHomeButton`, `RectMask2D`, **0 Sub-Canvas `overrideSorting = true`**).
   - `[MenuItem("<GameName>/3. Build Scenes (<GameName>LoadingScene & <GameName>GameScene)")]` (dựng đúng cây Child GameObjects dưới `[Prefix]GameController`, `RootCanvas` `sortingOrder = 100`, cập nhật `EditorBuildSettings` Index 0 & 1).
2. Chạy menu **`DTN/UI/Sync ViewInfoSystem From Resources/Views`** (`DTNViewInfoAutoSync`) để đồng bộ sạch `Resources/ViewInfoSystem.asset`.
3. Kiểm tra Unity Console (qua Unity MCP `read_console`) xác nhận **0 Compile Errors, 0 Missing Script, 0 Null Serialized Reference**.

### Giai đoạn 7: Kiểm Chứng Trực Quan 1:1 Trong Unity Play Mode & Profiler Audit
1. Khởi chạy **Unity Play Mode** (qua Unity MCP), dùng `TestMode` + `TestLevelPickerView` chuyển qua đầy đủ các màn hình: `Loading`, `Home/Menu`, `InGame` (Level 1 + các Level có Obstacle/Boss), `Shop`, `Result (Win/Lose)`, `Revive`, `Setting`, và các hiệu ứng Booster/VFX.
2. Chụp ảnh màn hình từng trạng thái và mở xem trực tiếp (`read_file`) đối chiếu 1:1 với `references/phone_refs/`:
   - Không có viền/vách ngăn gấp đôi, không méo hình nền, không lệch Z-Order (`World-Space <= 50` vs `UI >= 100`), không răng cưa/vỡ nét trên Sprite & Spine, không rớt `TMP SubMeshUI`.
3. Ghi lại bảng đo Profiler thực tế (`FPS`, `SetPass Calls`, `Draw Calls`, `SRP Batcher`, `Triangles`, `Vertices`) kèm bằng chứng ảnh Play Mode.
4. Báo cáo kết quả hoàn chỉnh cho Studio Director (tuyệt đối chờ xác nhận trước khi thực hiện bất kỳ thao tác `git commit` / `git push` nào).
