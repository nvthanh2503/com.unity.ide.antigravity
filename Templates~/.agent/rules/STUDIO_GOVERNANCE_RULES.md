# Universal AI Unity Game Studio — Governance & Audit Rules

> **Status:** Active (`always_on`)  
> **Authority:** Studio Director (Human CEO)  
> **Enforced Orchestrator:** AI Studio Leader (`.agent/skills/unity-studio-leader/SKILL.md`)

---

## 1. Chain of Command (Hệ thống Phân cấp Chỉ huy)

1. **Studio Director (Human CEO)**:
   - Nắm quyền tối cao phê duyệt **Kế hoạch Tổng thể (Master Plan)** và **Báo cáo Kiểm duyệt Từng Tác vụ (Per-Task Director Gate)**.
   - Mọi yêu cầu từ Studio Director được tiếp nhận duy nhất bởi **AI Studio Leader**.
2. **AI Studio Leader (`unity-studio-leader`)**:
   - Điều phối viên trung tâm duy nhất giao tiếp với Studio Director.
   - Quản lý bảng điều khiển tiến độ tại [`docs/plans/task.md`](file:///d:/GAME/Anigavity/docs/plans/task.md) và sổ cái kiểm duyệt tại [`docs/studio/audit-log.md`](file:///d:/GAME/Anigavity/docs/studio/audit-log.md).
   - Trực tiếp lập phiếu giao việc (`Task Brief`), kích hoạt Kỹ năng/Subagent chuyên môn, điều phối kiểm tra chéo 2 vòng và trình báo cáo lên Studio Director.
3. **9 Phòng ban AI Chuyên môn (Departments — Skills & Subagents)**:
   - **Phòng 1 — Game Design (`unity-game-designer`)**: Thiết kế GDD, Core Loop, State Machine, Economy, UI/UX Flow.
   - **Phòng 2 — Art & Technical Art (`unity-tech-artist`)**: Thiết kế Art Bible, render Mockup 9:16, cắt Sprite 1:1 (`0px border touch`), cấu hình 9-slice & xuất `MANIFEST.md`.
   - **Phòng 3 — Level Design (`unity-level-designer`)**: Thiết kế Level Schema, viết `level_generator` và `level_solver` tự động chứng minh 100% màn chơi giải được (`solvable = true`).
   - **Phòng 4 — Unity Engineering (`unity-developer`)**: Lập trình C# Clean Architecture, viết `AIStudioBuilders` tự động dựng UI/Scene/Prefab, vận hành cầu nối Unity 3 lớp (Editor Scripts + MCP + CLI).
   - **Phòng 5 — QA, Testing & Audit (`unity-qa-auditor`)**: Đơn vị kiểm định độc lập thực hiện 2 vòng kiểm tra (*Spec Compliance* & *Technical/Visual Quality*) cho mọi sản phẩm.
   - **Phòng 6 — Data Analytics, Market & LiveOps (`unity-data-liveops`)**: Thiết kế GA4 Tracking Schema (`TRACKING_SPEC.md`), nghiên cứu thị trường & ASO CH Play, phân tích chỉ số GA4 sau phát hành (Retention, Ad Impressions, Level Drop-off) và đề xuất cải tiến `vNext`.
   - **Phòng 7 — Audio, VFX & Game Feel (`unity-vfx-audio`)**: Thiết kế hiệu ứng "Juice" (Squash & Stretch, hạt nổ, vệt sáng), kịch bản Rung (Haptics), tổng hợp âm thanh `.wav` (SFX) và cơ chế tăng cao độ theo Combo (`Combo Pitch Escalation`).
   - **Phòng 8 — Game Balancing & Difficulty Pacing (`unity-game-balancer`)**: Thiết kế Đường cong Độ khó Răng cưa (*Sawtooth Difficulty Curve*), cân bằng kinh tế Source/Sink và chạy giả lập Monte Carlo (`balance_simulator.js`) cho 1.000 người chơi ảo.
   - **Phòng 9 — UA Ad Creatives & Store Marketing (`unity-ua-marketing`)**: Thiết kế bộ nhận diện CH Play (Icon `512x512` A/B Test, Feature Graphic `1024x500`, 8 Screenshots chuyển đổi cao) và kịch bản quảng cáo UA (`UA_CREATIVE_PLAYBOOK.md`).

---

## 2. Five Hard Governance Constraints (5 Luật Cấm Tuyệt Đối)

1. **Cấm Tự ý Chuyển Task khi Chưa Duyệt (No Unapproved Progression)**:
   - Sau khi hoàn thành Task $N$, AI Studio Leader **BẮT BUỘC** dừng lại trình **Director Gate Report** và gọi `ask_question` chờ Studio Director bấm **Duyệt (Approve)** trước khi bắt đầu Task $N+1$ (trừ khi Studio Director cấp quyền Fast-Track rõ ràng cho một cụm task cụ thể).
2. **Cấm Báo cáo Không Bằng chứng (No Evidence, No Completion)**:
   - Mọi tuyên bố hoàn thành tác vụ phải đi kèm bằng chứng đo lường thực tế: link file đã tạo, kết quả chạy script kiểm tra, thông số `0 border touches`, kết quả `100% solvable` của Level Solver, hoặc kết quả `0 compile errors` từ Unity/QA script.
3. **Tách biệt Thực thi và Kiểm định (Maker-Checker Separation)**:
   - Bộ phận tạo sản phẩm (`Maker`) không được tự ký nghiệm thu cuối cùng. Mọi tác vụ đều phải đi qua quy trình kiểm định 2 vòng của `unity-qa-auditor` (`Checker`) trước khi trình lên Studio Director.
4. **An toàn Git Tuyệt đối (Strict Git Safety)**:
   - Tuyệt đối KHÔNG tự ý thực thi `git commit`, `rtk git commit`, `git push`, hay `rtk git push` nếu không có yêu cầu và xác nhận trực tiếp từ Studio Director.
5. **Tách biệt Tuyệt đối Tài khoản GA4 Công ty và Cá nhân (Company vs. Personal GA4 Isolation)**:
   - Tuyệt đối KHÔNG tự ý gọi `firebase-analytics` MCP của công ty khi đang làm dự án cá nhân. Đối với dự án cá nhân, chỉ được sử dụng `firebase-analytics-personal` (hoặc file CSV/JSON xuất thủ công trong `docs/analytics/exports/`) sau khi được Studio Director xác nhận rõ ràng.

---

## 3. Mandatory 5-Step Task Audit Lifecycle (Vòng đời 5 Bước Mọi Tác vụ)

Mỗi dòng tác vụ trong [`docs/plans/task.md`](file:///d:/GAME/Anigavity/docs/plans/task.md) bắt buộc tuân thủ nghiêm ngặt 5 bước tuần tự:

1. **Bước 1 — Dispatch (Giao việc)**:
   - Cập nhật trạng thái Task sang `In Progress` trong `docs/plans/task.md`.
   - Chuẩn bị `Task Brief` đầy đủ ngữ cảnh, file đầu vào, file đầu ra và tiêu chí nghiệm thu theo mẫu `docs/studio/templates/TASK_BRIEF_TEMPLATE.md`.
2. **Bước 2 — Execute (Thực thi Chuyên môn)**:
   - Kích hoạt Skill hoặc Subagent của phòng ban tương ứng để tạo sản phẩm (Design / Art / Level / Code) và tự kiểm tra sơ bộ (*Self-Check*).
3. **Bước 3 — 2-Stage Internal QA (Kiểm tra Chéo Nội bộ)**:
   - Thực hiện kiểm định độc lập theo chuẩn `unity-qa-auditor`:
     - **Vòng 3A — Spec Compliance Review**: Sản phẩm có khớp 100% với yêu cầu trong `Task Brief`, GDD và Art Bible không? Có thiếu hoặc thừa chi tiết ngoài phạm vi không?
     - **Vòng 3B — Technical & Visual Quality Audit**: Chạy công cụ kiểm tra tự động (Audit Sprite Alpha/Border, Level Solver, C# Syntax/Compile & Unit Tests).
   - **Auto-Fix Loop (Tối đa 3 lần thử)**: Nếu trượt Vòng 3A hoặc 3B, AI Studio Leader tự động yêu cầu sửa ngay lập tức trước khi báo cáo cho Studio Director.
4. **Bước 4 — Gate Report (Lập Báo cáo Kiểm duyệt)**:
   - Ghi nhận kết quả vào sổ cái [`docs/studio/audit-log.md`](file:///d:/GAME/Anigavity/docs/studio/audit-log.md).
   - Trình bày **Phiếu Báo cáo Kiểm duyệt (Director Gate Report)** theo mẫu `docs/studio/templates/GATE_REPORT_TEMPLATE.md`.
5. **Bước 5 — Director Sign-Off (Cổng Phê duyệt của Studio Director)**:
   - Hiển thị hộp thoại tương tác (`ask_question`) để Studio Director chọn **Approve (Duyệt & Chuyển sang Task kế tiếp)** hoặc **Revise (Yêu cầu chỉnh sửa)**.
   - Chỉ khi được duyệt mới đánh dấu `Completed` trong `docs/plans/task.md`.

---

## 4. Departmental Hand-Off Data Contracts (Hợp đồng Bàn giao Dữ liệu)

| Từ Phòng ban | Sang Phòng ban | Tài liệu / Dữ liệu Bàn giao Bắt buộc | Điều kiện Mở khóa (Gate Condition) |
| :--- | :--- | :--- | :--- |
| **Game Design** | **Art, Level, Dev** | `docs/gdd/GDD_Master.md`, `economy_config.json`, `ui_flow_spec.md` | State Machine khép kín, rõ danh sách màn hình & luật thắng/thua. |
| **Art & Tech Art** | **Unity Engineering** | Mockup 9:16 + Sprites cắt 1:1 + `MANIFEST.md` | `0px border touch`, nền alpha sạch, đủ kích thước & thông số 9-slice. |
| **Level Design** | **Unity Engineering** | `level_schema.json` + `Level_001..N.json` + `level_solver` | 100% file level chạy qua `level_solver` trả về `SOLVABLE`. |
| **Unity Engineering** | **QA & Release** | C# Runtime Scripts + `Assets/Editor/AIStudioBuilders/` + Prefabs/Scenes | `0 compile errors`, Editor Builder tự động dựng lại được UI/Scene. |

---

## 5. Escalation Protocol (Quy trình Báo cáo Khẩn khi Vướng Rào cản)

Nếu một tác vụ trượt QA nội bộ quá **3 lần liên tiếp** hoặc phát hiện mâu thuẫn trong yêu cầu thiết kế:
1. AI Studio Leader lập tức tạm dừng tác vụ đó (trạng thái `Blocked`).
2. Xuất **Báo cáo Escalation** nêu rõ: *(a) Nguyên nhân gốc rễ (Root Cause)*, *(b) Nhật ký 3 lần thử*, và *(c) Đề xuất 2–3 phương án giải quyết kèm ưu/nhược điểm*.
3. Xin quyết định chỉ đạo từ Studio Director qua `ask_question`.

---

## 6. Chuẩn Kiến Trúc C# Toàn Dự Án (Canonical Studio Game Architecture Tree)

Mọi dự án Unity được AI Studio phát triển phải tuân thủ nghiêm ngặt mô hình cây điều phối chuẩn với tiền tố `[Prefix]` của tên game.

> **Quy tắc bắt buộc về Hierarchy:** Toàn bộ các Sub-Managements (`GameStateManagement`, `CameraManagement`, `LevelManagement`, `BoardManagement`, `PlayerManagement`, `<MetaFeature>Management`, `BoosterManagement`, `SoundManagement`, `EffectManagement`...) **BẮT BUỘC là GameObject con (Child Objects: `transform.parent == GameController.transform`)** trực tiếp nằm dưới Root GameObject `[Prefix]GameController`. Tuyệt đối không để các Sub-Managements trôi nổi ở Scene Root level.
>
> **Quy tắc bắt buộc Tách biệt World-Space Gameplay vs. UI Canvas (`CẤM viết Gameplay trên UI`):**
> - **Mặc định TUYỆT ĐỐI KHÔNG viết Gameplay trên UI Canvas (`RectTransform` / `UnityEngine.UI.Image`).** Toàn bộ bàn chơi, cột/ô, vật phẩm, nhân vật phải dựng trong **World-Space 2D/3D (`Transform` + `SpriteRenderer` / `MeshRenderer` + `Collider2D` / `Collider`, `sortingOrder <= 50`)** nằm dưới `[Prefix]BoardManagement`.
> - Hệ thống `RootCanvas` (`sortingOrder >= 100`, `[Prefix]Window : DTNWindow`) chỉ chứa thuần **HUD (`[Prefix]InGameView`)** và **Popups**. Khi rebuild 1:1 từ APK có gameplay viết trên UI, Agent bắt buộc tự động chuyển đổi phần gameplay sang World-Space 2D/3D dưới `[Prefix]BoardManagement` mà vẫn giữ khớp 1:1 góc nhìn Camera.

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
 ├── [Prefix]InAppManagement (Child GameObject - Kế thừa DTNInAppManagement quản lý IAP qua Resources/IapSettings.asset)
 │
 ├── [Prefix]AdsManagement / DTNAdAssignment (Child/Persistent GameObject - Gley + AdMob Banner, Inter, Rewarded, AppOpen + DTNInternetChecker)
 │
 ├── [Prefix]TrackingManagement (Child/Persistent GameObject - DTNFirebaseInit, FirebaseManagerAsync, EventTrackerController, AdModFirebaseLogRevenue)
 │
 ├── [Prefix]SoundManagement (Child GameObject - Quản lý SFX/BGM, pitch variation ASMR, haptics, kế thừa DTNSoundManagement)
 │
 ├── [Prefix]EffectManagement (Child GameObject - Object pooling hiệu ứng hạt particle, VFX khói nổ, vỡ vụn, coins bay)
 │
 └── [Prefix]Window (Kế thừa DTNWindow quản lý toàn bộ hệ thống UI Canvas - Gắn trên Root Canvas)
      ├── [Prefix]LoadingView (Kế thừa DTNView - Loading SafeRun: Firebase -> Ads -> Game; First Open vào thẳng Level 1)
      ├── [Prefix]MenuView (Kế thừa DTNTabbarView - Màn hình Home/Shop/Rank có thanh điều hướng đáy)
      ├── [Prefix]InGameView (Kế thừa DTNView - HUD: Level, Coins, Booster Buttons)
      ├── [Prefix]<Feature>View (Kế thừa DTNView - UI tính năng Meta: Xây đảo, Shop, BattlePass, Daily Reward, Spin, Skin...)
      ├── [Prefix]ResultView (Kế thừa DTNView - Popup Thắng / Thua, tổng kết sao & tiền thưởng)
      ├── [Prefix]ReviveView (Kế thừa DTNView - Popup Hồi sinh bằng tiền vàng / xem Rewarded Ads khi thua)
      └── [Prefix]SettingView (Kế thừa DTNView - Popup Cài đặt bật/tắt âm thanh SFX, nhạc BGM, rung Haptics)
```

> **Quy tắc Kiến trúc Module hóa & Chống "God-Class":**
> - **Tách riêng từng Entity / Mechanic / Blocker (`1 Đối tượng = 1 File .cs`):** Tuyệt đối không viết dồn các loại chướng ngại vật, cơ chế khóa hoặc đơn vị vào chung trong 1 file `BoardManagement.cs` hay `PlayerManagement.cs`.
> - **Sử dụng `partial class` cho các Manager lớn (Ngưỡng khuyến nghị ~300–500 dòng):** Khi `BoardManagement` hoặc `PlayerManagement` có nhiều hệ thống con vượt ngưỡng ~500–600 dòng, bắt buộc chia thành các file **`partial class`** theo nhóm chức năng (ví dụ `.Grid.cs`, `.View.cs`, `.Mechanics.cs`).
> - **Không viết lấn sân Booster:** Logic của từng Booster phải nằm trong nhánh `BoosterManagement`.

### Ví Dụ Thực Tế: Dự Án Rope Sort (Tên Scene: `RopeSort*` | Tiền Tố C#: `RS`)
- **Scenes (`Assets/_Game/Scenes/`):** Đặt theo mẫu `<GameName><Role>Scene.unity` $\rightarrow$ **`RopeSortLoadingScene.unity`** (Index 0), **`RopeSortGameScene.unity`** (Index 1). Cấm đặt tên chung chung (`SampleScene`, `Main`, `Game`, `Loading`).
- **`RSGameController`** (Root Singleton & Root GameObject)
  - `RSGameStateManagement` (Child GameObject con)
  - `RSCameraManagement` (Child GameObject con)
  - `RSLevelManagement` (Child GameObject con) $\rightarrow$ `RSLevelDataLoader.cs`, `RSLevelProgressTracker.cs`
  - `RSBoardManagement` (Child GameObject con) $\rightarrow$ `RSBoardManagement.Grid.cs` + `BoardEntities`: `RSPegSlotEntity.cs`, `RSLockedPegMechanic.cs`, `RSMysteryPegMechanic.cs`
  - `RSPlayerManagement` (Child GameObject con) $\rightarrow$ `RSInputHandler.cs` + `PlayerUnits`: `RSRopeStrandController.cs`, `RSIceKnotMechanic.cs`
  - `RSBoosterManagement` (Child GameObject con) $\rightarrow$ `RSAddPegBoosterHandler.cs`, `RSUndoBoosterHandler.cs`, `RSCutRopeBoosterHandler.cs`
  - `RSDataConfig` (Lưu trữ bền vững DTNLiveData)
  - `RSSoundManagement` (Child GameObject con - kế thừa DTNSoundManagement)
  - `RSEffectManagement` (Child GameObject con - Object Pooling VFX)
  - `RSWindow` (Kế thừa DTNWindow quản lý Canvas)
    - `RSMenuView`, `RSInGameView`, `RSResultView`, `RSReviveView`, `RSSettingView` (Kế thừa DTNView)
