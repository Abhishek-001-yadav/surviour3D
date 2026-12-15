# Survivors3D – Project Audit Report

**Source Repository:** `https://github.com/DawidJerka/Survivors3D.git` (commit `7ab573f`)  
**Unity Version:** `6000.5.8f1` (`5cb7df797b7d`)  
**Scope:** Full Architecture, C# Quality, Gameplay, Performance, Security & Project Integrity Audit (Phase 1)

---

## 1. Executive Summary

Survivors3D is a well-structured vertical slice of a 3D survivor-like action game built on Unity 6 and URP. Its core systems (`Weapon`, `TimedWeapon`, `PassiveData`, `DifficultyStageData`, `Health`, `PlayerLoadout`) follow clean single-responsibility principles and ScriptableObject-driven configuration.

The audit uncovered several critical wiring bugs (notably `ArenaBounds` not attached/wired to `EnemySpawner`, missing footstep audio on `Enemy_Runner`), runtime edge cases (dead-target projectile hits, world-space recoil drift, hardcoded WASD polling, `Time.timeScale` conflicts), and significant GC/instantiation overhead (no object pooling and per-shot `GameObject.FindGameObjectsWithTag` queries). All confirmed Phase 1 bugs and performance bottlenecks have been addressed while preserving the original gameplay and all third-party assets.

---

## 2. Unity Architecture Audit

- **Folder Organization:** Clean separation across `Assets/Scripts/{Audio,Combat,Core,Enemies,Environment,Passives,Player,Progression,UI,Weapons}`, `Assets/Prefabs/`, `Assets/ScriptableObjects/`, and `Assets/Scenes/`.
- **Scene Management:** Single gameplay scene `Assets/Scenes/Game.unity` registered in `ProjectSettings/EditorBuildSettings.asset`.
- **Prefab & Component Architecture:** Clear separation between physics/logic roots (`Player`, `Enemy_Basic`, `Enemy_Runner`) and visual/animator child hierarchies (`Visuals`).
- **Findings Resolved in Phase 1:**
  - `ArenaBounds` existed in `Assets/Scripts/Environment/ArenaBounds.cs` but was unattached in `Game.unity` and unassigned on `EnemySpawner`.
  - `Enemy_Runner.prefab` lacked the child `AudioSource` (`EnemyFootsteps_ARC`) that `Enemy_Basic.prefab` had wired to `AnimationFootstepEvents`.
  - `LevelUpManager` and `GameOverManager` mutated `Time.timeScale` independently.

---

## 3. C# Code Quality Audit

- **Script Count:** 52 original project-owned scripts (59 total after Phase 1 additions: `GameTimeManager`, `IPoolable`, `PooledObject`, `PooledParticleEffect`, `PoolManager`, `PlayerRegistry`, `EnemyRegistry`).
- **Issues Found & Fixed:**
  - **Redundant code:** `EnemySpawner.SpawnEnemy()` calculated `randomDirection`/`spawnPosition` and immediately discarded it when calling `TryGetSpawnPosition`.
  - **Null & edge-case guards:** Missing null checks for `player` in `EnemySpawner`, `enemySpawner` / null stage entries in `GameDirector`, `tilePrefab` in `FloorGridGenerator`, `bladePrefab` in `OrbitingBladesWeapon`, and zero-length direction vectors in `MagicMissileWeapon`, `EnemySpawner`, `EnemyMovement`, and `Projectile`.
  - **Lifecycle bugs:** `EnemyInitializer` applied stats in `Start()` (incompatible with pooling), `Health.SetBaseMaxHealth` did not reset `IsDead`, `PlayerHitFeedback.OnDisable` did not stop its flash coroutine or reset overlay alpha, and `FloorGridGenerator.Clear()` used `DestroyImmediate` unconditionally.
  - **Input & Smoothing:** `PlayerMovement` bypassed `InputSystem_Actions.inputactions` via hardcoded `Keyboard.current` WASD checks; `CameraFollow` used frame-rate-dependent `smoothSpeed * Time.deltaTime` smoothing.
  - **Naming & Comments:** `MagicMissleData.cs` had a filename typo (renamed to `MagicMissileData.cs` preserving GUID `86760cd031aca8e41937f2b296d75a53`); mixed Polish/English comments were standardized to English.

---

## 4. Gameplay Audit

- **Player Movement & Health:** Rigidbody XZ movement with interpolation, invulnerability frames (`0.5s`), damage flash, and camera shake function as intended.
- **Enemy AI & Spawning:** Weighted spawning across 4 difficulty stages (`0s`, `60s`, `120s`, `180s`). Now constrained to `ArenaBounds` (`72x72`, `cornerRadius = 8`, `spawnMargin = 1.5`).
- **Weapons & Combat:** `MagicMissileWeapon` and `OrbitingBladesWeapon` both share `Weapon` / `PlayerLoadout`. Fixed `Projectile` hitting already-dead enemies.
- **Progression Balance Note:** `Game.unity` configures `PlayerExperience.startingExperienceToNextLevel` to `1` (versus `5` default in C#). Git history (`fedb37f`) shows this was set from the initial progression commit; preserved intentionally per Phase 1 rules.

---

## 5. Performance Audit

- **Object Pooling (Implemented):** Added `PoolManager`, `PooledObject`, `IPoolable`, and `PooledParticleEffect` for enemies, projectiles, experience gems, `MagicMissileVFX`, and `MagicMissileImpactSfx`.
- **Scene Queries (Eliminated):**
  - Replaced `GameObject.FindGameObjectsWithTag("Enemy")` per Magic Missile shot in `EnemyTargeting` with zero-allocation `EnemyRegistry.ActiveEnemies` iteration.
  - Replaced `GameObject.FindGameObjectWithTag("Player")` in every `EnemyMovement` and `ExperienceGem` instance with `PlayerRegistry`.
- **Known Remaining Asset/Physics Characteristics (Not Modified in Phase 1):**
  - Enemy models (`Sci-Fi Robots Bundle`) are high-poly (46K–70K triangles, no LODs) per the asset pack's `ReadMe.txt`, with Stage 04 allowing up to `maxEnemies: 100`.
  - All gameplay colliders remain on layer `0` (`Default`) with the default all-on `DynamicsManager` collision matrix.
  - Three `192 MB` skybox cubemaps (`576 MB` total) and duplicate `.obj`/`.gltf` asset pack files remain in `Assets/` per the third-party asset preservation rule.

---

## 6. Security & Integrity Audit

- **Credentials / Secrets:** None found in scripts, `.vscode/`, or `Packages/manifest.json`.
- **Nested Git / Submodules:** None present.
- **Missing Scripts / Broken References:** Zero missing script references (`m_Script: {fileID: 0}`) in `Game.unity` or project prefabs. (Unity's built-in `DefaultVolumeProfile.asset` contains a standard stripped `CopyPasteTestComponent2` stub from Unity's URP template.)
- **Orphaned Metadata Fixed:** Removed 4 orphaned `.meta` files (`Assets/Editor.meta`, `Assets/YughuesFreeMetalMaterials.meta`, `Assets/Art/Models.meta`, `Assets/Prefabs/Characters.meta`) that had no corresponding folder/asset and 0 GUID references.
