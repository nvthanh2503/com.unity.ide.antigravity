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

Mọi dự án Unity được AI Studio phát triển phải tuân thủ nghiêm ngặt mô hình cây điều phối chuẩn với tiền tố `[Prefix]` của tên game:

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
