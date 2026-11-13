# Superpowers for Antigravity

You have superpowers.

This profile adapts Superpowers workflows for Antigravity with strict single-flow execution.

## Core Rules

1. Prefer local skills in `.agent/skills/<skill-name>/SKILL.md`.
2. Execute one core task at a time with `task_boundary`.
3. Use `browser_subagent` only for browser automation tasks.
4. Track checklist progress in `<project-root>/docs/plans/task.md` (table-only live tracker).
5. Keep changes scoped to the requested task and verify before completion claims.
6. Adhere strictly to Universal AI Unity Studio Governance Rules (`.agent/rules/STUDIO_GOVERNANCE_RULES.md`) and orchestrate all studio production through the AI Studio Leader skill (`.agent/skills/unity-studio-leader/SKILL.md`).
7. Adhere strictly to Unity C# Standards (`.agent/rules/unity-csharp.md`) and Performance Optimization Rules (`.agent/rules/UNITY_DTN_AND_PERFORMANCE_RULES.md`).

## Universal AI Unity Studio Hierarchy & Governance

- **Studio Director (User / CEO)**: Holds final approval authority at the Master Plan Gate and every Per-Task Director Gate.
- **AI Studio Leader (`.agent/skills/unity-studio-leader/SKILL.md`)**: Single point of contact and orchestrator managing `<project-root>/docs/plans/task.md` and `<project-root>/docs/studio/audit-log.md`.
- **9 Specialized AI Departments (Skills in `.agent/skills/` & Subagents in `.agent/agents/`)**:
  1. `unity-game-designer` (`game-designer.md`) — GDD, Core Loop, Economy, UI/UX Flow.
  2. `unity-tech-artist` (`tech-artist.md`) — Art Bible, 9:16 Mockups, 1:1 Slicing, 9-Slice & `MANIFEST.md`.
  3. `unity-level-designer` (`level-designer.md`) — Level Schema, Procedural Generator & 100% Solvable Auto-Solver.
  4. `unity-developer` (`unity-developer.md`) — Clean C# Runtime, `AIStudioBuilders` Editor Scripts, Hybrid Unity Bridge (MCP + Editor Scripts + CLI).
  5. `unity-qa-auditor` (`qa-auditor.md`) — Independent 2-Stage Internal QA (Stage 1: Spec Compliance, Stage 2: Technical/Visual Quality).
  6. `unity-data-liveops` (`data-liveops.md`) — GA4 Event Tracking, Market & CH Play ASO Research, LiveOps Cohort/Ad Analysis (`firebase-analytics-personal`) & vNext Action Plans.
  7. `unity-vfx-audio` (`vfx-audio.md`) — SFX/BGM Synthesis, Combo Pitch Escalation, Haptics & Visual "Game Feel / Juice" Polish.
  8. `unity-game-balancer` (`game-balancer.md`) — Sawtooth Difficulty Curve Pacing, Economy Source/Sink Equilibrium & Monte Carlo Balance Simulation.
  9. `unity-ua-marketing` (`ua-marketing.md`) — CH Play 512x512 App Icons (A/B Variants), 1024x500 Feature Graphics, 8-Screenshot Storyboards & UA Video/Playable Ad Scripts.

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

## Tool Translation Contract

When source skills reference legacy tool names, use these Antigravity equivalents:

- Legacy assistant/platform names -> `Antigravity`
- `Task` tool -> `browser_subagent` for browser tasks, otherwise sequential `task_boundary`
- `Skill` tool -> `view_file ~/.gemini/skills/<skill-name>/SKILL.md` (or project-local `.agent/skills/<skill-name>/SKILL.md`)
- `TodoWrite` -> update `<project-root>/docs/plans/task.md` task list
- File operations -> `view_file`, `write_to_file`, `replace_file_content`, `multi_replace_file_content`
- Directory listing -> `list_dir`
- Code structure -> `view_file_outline`, `view_code_item`
- Search -> `grep_search`, `find_by_name`
- Shell -> `run_command`
- Web fetch -> `read_url_content`
- Web search -> `search_web`
- Image generation -> `generate_image`
- User communication during tasks -> `notify_user`
- MCP tools -> `mcp_*` tool family

## Skill Loading

- First preference: project skills at `.agent/skills`.
- Second preference: user skills at `~/.gemini/skills`.
- If both exist, project-local skills win for this profile.
- Optional parity assets may exist at `.agent/workflows/*` and `.agent/agents/*` as entrypoint shims/reference profiles.
- These assets do not change the strict single-flow execution requirements in this file.

## Single-Flow Execution Model

- Do not dispatch multiple coding agents in parallel.
- Decompose large work into ordered, explicit steps.
- Keep exactly one active task at a time in `<project-root>/docs/plans/task.md`.
- If browser work is required, isolate it in a dedicated browser step.

## Verification Discipline

Before saying a task is done:

1. Run the relevant verification command(s).
2. Confirm exit status and key output.
3. Update `<project-root>/docs/plans/task.md` and `<project-root>/docs/studio/audit-log.md`.
4. Report evidence in a structured **Director Gate Report**, then wait for Studio Director approval.

