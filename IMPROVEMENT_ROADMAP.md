# Survivors3D – Improvement Roadmap

## Phase 1: Stability, Bug Fixes & Performance (Completed)

- Centralized `Time.timeScale` coordination (`GameTimeManager`) across Level-Up and Game Over states.
- Scene-scoped object pooling (`PoolManager`, `PooledObject`, `IPoolable`, `PooledParticleEffect`) for:
  - Enemies (`Enemy_Basic`, `Enemy_Runner`)
  - Projectiles (`MagicProjectile`)
  - Experience gems (`ExperienceGem`)
  - Impact VFX (`MagicMissileVFX`)
  - Impact SFX (`MagicMissileImpactSfx` via updated `DestroyAfterTime`)
- Zero-allocation `EnemyRegistry` replacing `GameObject.FindGameObjectsWithTag("Enemy")` in `EnemyTargeting`.
- Cached `PlayerRegistry` replacing repeated `GameObject.FindGameObjectWithTag("Player")` calls in `EnemyMovement` and `ExperienceGem`.
- Input System integration (`InputSystem_Actions.inputactions` `Player/Move`) in `PlayerMovement` supporting WASD, Arrow keys, and Gamepad.
- Scene & prefab fixes: `ArenaBounds` attached and wired to `EnemySpawner`, `Enemy_Runner` footstep `AudioSource` wired, local-space `EnemyHitFeedback`, frame-rate-independent `CameraFollow`, and orphaned `.meta` cleanup.
- Comprehensive documentation and third-party license review (`LICENSE_REVIEW.md`).

---

## Phase 2: Gameplay & Presentation Expansion (Planned – Not Implemented)

The following enhancements remain scoped for future Phase 2 development upon approval:

1. **Improved Enemy AI:** Boids-style separation/steering so enemy hordes do not stack onto a single point, plus ranged/charger behavior.
2. **Additional Enemy Types:** Tank/Brute and Ranged enemy archetypes utilizing existing `Sci-Fi Robots Bundle` models (`Robert`, `Catherine`, `Paperman`) with dedicated `EnemyData` assets.
3. **New Weapons:** Area-of-effect Pulse Aura / Shockwave and Chain Lightning / Laser weapon deriving from `Weapon` / `TimedWeapon`.
4. **Weapon & Passive Upgrade Depth:** Multi-stat scaling (damage, projectile count, pierce, area) and a Pickup Range passive item.
5. **Expanded Hit & Combat Feedback:** Enemy hit-flash shader/emissive pulse, floating damage numbers, and low-health HUD pulse.
6. **Enhanced HUD:** Kill counter, active weapon/passive loadout bar with level indicators, and stage transition notifications.
7. **Pause & Resume System:** `Escape` / `P` pause menu hooking into `GameTimeManager` (`TimePauseReason.Pause`) with Resume, Restart, and Audio controls.
8. **Expanded Game-Over Summary:** Survival duration, level reached, enemies defeated, and final build breakdown.
9. **Progression & Wave Milestones:** Mini-boss wave spawns and tuned XP curve balancing.
10. **Audio & VFX Polish:** Centralized pooled `AudioManager` with AudioMixer groups, weapon fire SFX, level-up stinger, and enemy death burst VFX.

---

## Technical Optimization Backlog (Post-Phase 1)

- **Dedicated Physics Layers:** Separate `Player`, `Enemy`, `PlayerProjectile`, `OrbitingBlade`, `Pickup`, and `Environment` layers in `TagManager` / `DynamicsManager` to reduce unnecessary broadphase/narrowphase pair checks.
- **Enemy Mesh LODs / Optimization:** Generate LODs or decimated meshes for `Sci-Fi Robots Bundle` enemy prefabs (currently 46K–70K triangles per enemy).
- **AudioMixer Routing:** Route SFX containers through a Unity `AudioMixer` for volume control and ducking.
