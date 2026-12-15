# surviour3D

> An exact project replica of the **Survivors3D** 3D sci-fi survivor-like action game built with **Unity 6 (`6000.5.8f1`)** and **Universal Render Pipeline (URP)**.

![Gameplay](Docs/Media/gameplay.gif)

---

## Replica Description

**Survivors3D_Replica** (`surviour3D`) is an exact, decoupled working copy of the **Survivors3D** Unity project, created for standalone experimentation, testing, and future development without modifying the original project directory or inheriting its prior Git history.

- **Exact Parity:** Preserves all `3,816` project files (`831.27 MB`), `1,967` asset GUIDs, `.meta` metadata, ScriptableObjects, prefabs, scenes, animations, audio containers, and Unity project settings (`6000.5.8f1`).
- **Decoupled Repository:** Initialized as a clean repository with Unity `.gitignore` rules (excluding `Library/`, `Temp/`, `Obj/`, `Build/`, `Logs/`, `UserSettings/`, and IDE cache folders) and Git LFS tracking via `.gitattributes`.
- **Unmodified Baseline:** No refactoring, gameplay changes, or asset replacements have been applied in this replica baseline.

---

## Gameplay Overview

Set inside a bounded 3D sci-fi arena (`ArenaBounds`: `72x72`, `cornerRadius = 8`, `spawnMargin = 1.5`), the player controls a robotic character against escalating waves of enemies while combat runs automatically:

1. **Starting Loadout:** `PlayerLoadout` in `Assets/Scenes/Game.unity` starts with **Orbiting Blades** (`OrbitingBladesData`), with **Magic Missile** (`MagicMissileData`) and passives available in the level-up pool (`LevelUpManager`).
2. **Difficulty Progression:** `GameDirector` advances through 4 timed `DifficultyStageData` stages (`Stage01`–`Stage04`: `0s`, `60s`, `120s`, `180s`), scaling spawn intervals (`1.2s` → `0.4s`), max enemy caps (`20` → `100`), enemy weights, and stat multipliers (`1.0x` → `1.3x` HP, `1.1x` speed, `1.2x` damage).
3. **Enemy Spawning & Pooling:** `EnemySpawner` spawns pooled `Enemy_Basic` and `Enemy_Runner` instances via `PoolManager` at `spawnDistance = 20` inside `ArenaBounds`.
4. **Automatic Combat:**
   - **Orbiting Blades (`OrbitingBladesWeapon`):** Spins persistent cyber-sword blades around the player, adding blades per upgrade level.
   - **Magic Missile (`MagicMissileWeapon`):** Queries `EnemyRegistry` via `EnemyTargeting` and fires pooled `Projectile` instances with pooled `MagicMissileVFX` and `MagicMissileImpactSfx`.
5. **Passives (`PassiveManager` / `PlayerStats`):**
   - **Max Health (`MaxHealthPassiveData`):** `+20%` max health per level (up to level 5).
   - **Movement Speed (`MovementSpeedPassiveData`):** `+10%` movement speed per level (up to level 5).
6. **Progression & States:** Defeated enemies drop pooled `ExperienceGem` pickups collected by `ExperienceCollector`. Leveling up pauses gameplay via `GameTimeManager` (`TimePauseReason.LevelUp`) and opens `LevelUpUI`; reaching `0` HP triggers `GameOverManager` (`TimePauseReason.GameOver`) and `GameOverUI` with scene restart.

---

## Architecture Summary

```text
GameTimeManager ([Flags] TimePauseReason: LevelUp | GameOver | Pause)
   ▲                       ▲
   │                       │
LevelUpManager      GameOverManager
   ▲                       ▲
   │                       │
PlayerExperience     Player Health ◄── PlayerDamageReceiver / PlayerHitFeedback
   ▲
   │
ExperienceCollector ◄── ExperienceGem (PoolManager)
                              ▲
GameDirector ──► EnemySpawner ─┴─► Enemy_Basic / Enemy_Runner (PoolManager)
                     │                    │
                ArenaBounds          EnemyInitializer ◄──► EnemyRegistry
                                                                ▲
PlayerMovement (InputSystem_Actions)                            │
PlayerLoadout ─┬─► WeaponManager ─► MagicMissileWeapon ──► EnemyTargeting
               │                 └─► OrbitingBladesWeapon
               └─► PassiveManager ─► PlayerStats
```

---

## Technology Stack

- **Unity Version:** `6000.5.8f1` (`5cb7df797b7d`)
- **Language:** C# (`59` project scripts under `Assets/Scripts/`)
- **Packages (`Packages/manifest.json`):**
  - Universal Render Pipeline (`com.unity.render-pipelines.universal` `17.5.0`)
  - Input System (`com.unity.inputsystem` `1.20.0`)
  - Cinemachine (`com.unity.cinemachine` `2.10.7`)
  - Unity UI (`com.unity.ugui` `2.5.0`) & TextMeshPro
  - AI Navigation (`com.unity.ai.navigation` `2.0.14`)
  - Burst (`1.8.30`), Collections (`6.5.0`), Mathematics (`1.4.0`), ShaderGraph (`17.5.0`), Timeline (`1.8.12`), Visual Scripting (`1.9.12`), Test Framework (`1.7.0`)

---

## Controls

| Action | Input |
| --- | --- |
| Move | `W` `A` `S` `D`, Arrow Keys, or Gamepad Left Stick |
| Select Level-Up Upgrade | Mouse Click |
| Restart after Game Over | UI Restart Button |

Combat is automatic.

---

## Installation & Running

1. Install **Unity `6000.5.8f1`** via Unity Hub.
2. Install **Git LFS** (`git lfs install`) before cloning so LFS-tracked models, textures, audio, and skybox cubemaps download properly.
3. Clone the repository:
   ```bash
   git clone https://github.com/Abhishek-001-yadav/surviour3D.git
   ```
4. Open the project folder in Unity Hub (`6000.5.8f1`) and allow Unity to import assets and resolve packages.
5. Open `Assets/Scenes/Game.unity`.
6. Press **Play**.

---

## Project Structure

```text
Survivors3D_Replica/
├── Assets/
│   ├── Animations/              # Player & Enemy animator controllers
│   ├── Art/                     # Materials, UI icons, and MagicMissileVFX
│   ├── Audio/                   # SFX clips & Audio Random Containers (*_ARC.asset)
│   ├── Prefabs/                 # Enemies, Pickups, Environment, UI, Weapons
│   ├── Scenes/
│   │   └── Game.unity           # Main gameplay scene (Build Settings index 0)
│   ├── ScriptableObjects/       # Enemies, Passives, Stages (01–04), Weapons
│   ├── Scripts/
│   │   ├── Audio/               # DestroyAfterTime (pool-aware)
│   │   ├── Combat/              # Health, EnemyTargeting
│   │   ├── Core/                # GameDirector, GameOverManager, GameTimeManager, Pooling/
│   │   ├── Enemies/             # Spawner, Registry, Movement, Init, Death, HitFeedback, Visuals
│   │   ├── Environment/         # ArenaBounds, FloorGridGenerator, AnimationFootstepEvents
│   │   ├── Passives/            # PassiveData, PassiveManager, MaxHealth, MovementSpeed
│   │   ├── Player/              # Movement, Registry, Stats, Loadout, CameraFollow, Feedback, Animation
│   │   ├── Progression/         # ExperienceGem, PlayerExperience, LevelUpManager, LevelUpOption
│   │   ├── UI/                  # PlayerHealthUI, PlayerExperienceUI, GameTimerUI, LevelUpUI, GameOverUI
│   │   └── Weapons/             # Weapon, TimedWeapon, MagicMissile*, OrbitingBlade*, Projectile
│   ├── Settings/                # URP assets & Volume profiles
│   └── InputSystem_Actions.inputactions
├── Docs/Media/gameplay.gif
├── Packages/                    # manifest.json & packages-lock.json
├── ProjectSettings/             # Unity project configuration
├── .gitattributes
├── .gitignore
├── BUG_TRACKER.md
├── DEVELOPMENT_NOTES.md
├── IMPROVEMENT_ROADMAP.md
├── PROJECT_AUDIT_REPORT.md
└── README.md
```

---

## Documentation

- [PROJECT_AUDIT_REPORT.md](PROJECT_AUDIT_REPORT.md) — Architecture, C# quality, gameplay, performance, and integrity findings.
- [BUG_TRACKER.md](BUG_TRACKER.md) — Log of Phase 1 bugs, root causes, and resolutions.
- [DEVELOPMENT_NOTES.md](DEVELOPMENT_NOTES.md) — Pooling lifecycle, registries, time management, and scene wiring notes.
- [IMPROVEMENT_ROADMAP.md](IMPROVEMENT_ROADMAP.md) — Completed Phase 1 items and planned Phase 2 roadmap.
