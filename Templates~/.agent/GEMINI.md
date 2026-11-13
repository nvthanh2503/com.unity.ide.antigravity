# Global Rules for Antigravity IDE in Unity Projects

## Auto-Initialize Superpowers
- Whenever you start a task in a project workspace, check if a `.agent` folder exists in the project root.
- If the `.agent` folder is not present, you MUST automatically propose and run the command `antigravity-superpowers init` to initialize the local Superpowers profile for the project.
- This guarantees that local superpowers (skills, workflows, and task tracking) are configured and used for every project.

## RTK - Rust Token Killer (Google Antigravity)
**Usage**: Token-optimized CLI proxy for shell commands.

### Rule
Always prefix shell commands with `rtk` to minimize token consumption.

Examples:
```bash
rtk git status
rtk cargo test
rtk ls src/
rtk grep "pattern" src/
rtk find "*.rs" .
rtk docker ps
rtk gh pr list
```

## Git Constraints (Commit & Push)
- NEVER execute `git commit`, `rtk git commit`, or create local commits automatically across any project unless explicitly requested by the user.
- NEVER execute `git push`, `rtk git push`, `rtk glab push`, or any commands that push code/commits to remote repositories (e.g., GitLab, GitHub) automatically.
- ALWAYS ask for explicit user confirmation before proposing or executing any git commit or remote push operations, including when prefixed with `rtk`.

## Unity DTN Framework & Performance Optimization Rules (`UNITY_DTN_AND_PERFORMANCE_RULES.md`)
- **Strict `DTN` Inheritance (Zero Modification in `Assets/ThirdPartities/DTN`):** Never add project-specific `using` directives or hardcoded project calls inside `Assets/ThirdPartities/DTN`. Always inherit in project scripts: `<Prefix>Window : DTNWindow`, `<Prefix>MenuView : DTNTabbarView`, `<Prefix>View : DTNView`, `<Prefix>SoundManagement : DTNSoundManagement`, `DTNButton`, `DTNLiveData<T>`, `DTNPoolingGameManager`, and `DTNMoveCoinBase`.
- **Mandatory Unity Performance Optimization Rules:**
  1. Never attach `Canvas (overrideSorting = true)` onto `DTNView` prefabs or individual animated HUD icons.
  2. Respect 3D-vs-UI `sortingOrder` boundaries (`ScreenSpaceCamera` Root `Canvas` `sortingOrder >= 100` vs 3D world-space `MeshRenderer`/`TextMeshPro` `sortingOrder <= 50`).
  3. Always pack UI sprite folders using `SpriteAtlasV2` (`2048x2048`, `enableRotation = false`, `enableTightPacking = false`) without altering Prefab hierarchies.
  4. Always pre-populate all 95 printable ASCII characters (`U+0020..U+007E`) onto **Atlas Page 0** (`2048x2048`) of the primary `TMP_FontAsset` and relegate CJK/Thai/extended glyphs to `fallbackFontAssetTable`.
  5. Prefer `RectMask2D` over Stencil `Mask` on rectangular `ScrollRect` viewports, and verify Draw Calls and SetPass Calls before/after.

## Studio Governance & Hierarchy (`STUDIO_GOVERNANCE_RULES.md`)
- **Studio Director (User / CEO)**: Holds final approval authority at the Master Plan Gate and every Per-Task Director Gate.
- **AI Studio Leader (`.agent/skills/unity-studio-leader/SKILL.md`)**: Single point of contact and orchestrator managing `<project-root>/docs/plans/task.md` and `<project-root>/docs/studio/audit-log.md`.
- **9 Specialized AI Departments:** Game Designer, Tech Artist, Level Designer, Unity Developer, QA Auditor, Data & LiveOps, VFX & Audio, Game Balancer, UA Marketing.

## Canonical Studio Game Architecture Tree
Mọi dự án Unity đều tuân thủ cây điều phối chuẩn với tiền tố `[Prefix]` của tên game:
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
