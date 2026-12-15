# Survivors3D – Development Notes

## 1. Centralized Time Management (`GameTimeManager`)

`Assets/Scripts/Core/GameTimeManager.cs` replaces direct `Time.timeScale = 0f / 1f` assignments in `LevelUpManager` and `GameOverManager`.

- Uses `[Flags] TimePauseReason` (`None`, `LevelUp`, `GameOver`, `Pause`).
- `Time.timeScale` stays `0f` whenever any pause reason flag is active and returns to `baseTimeScale` (`1f`) only when all flags are cleared.
- Includes `[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]` to reset static flags safely when Domain Reload is disabled.
- `GameOverManager.RestartGame()` calls `GameTimeManager.ResetAll()` before `SceneManager.LoadScene(...)`.

---

## 2. Object Pooling Lifecycle (`PoolManager` & `IPoolable`)

`PoolManager` (`Assets/Scripts/Core/Pooling/PoolManager.cs`) is a lazily instantiated, scene-scoped `MonoBehaviour` (no `DontDestroyOnLoad`) keyed by `prefab.GetInstanceID()`.

### Spawn / Despawn Flow
1. New instances are instantiated under an inactive `InactiveSpawnContainer` child so `PooledObject` (and `PooledParticleEffect` for `SpawnVfx`) are attached before `Awake()`/`OnEnable()` execute.
2. On spawn, the object is reparented, positioned/rotated, activated (`SetActive(true)`), and notified via `IPoolable.OnSpawnedFromPool()`.
3. On despawn (`PoolManager.Despawn`), `IPoolable.OnReturnedToPool()` resets state, `SetActive(false)` disables the instance, and it is pushed back onto its prefab stack.
4. Double-despawns are prevented by `PooledObject.IsInPool`.

### Pooled Systems
- **Enemies (`EnemySpawner` / `EnemyDeath` / `EnemyInitializer`):**
  - `EnemyInitializer.Initialize(healthMult, moveSpeedMult, damageMult)` resets `Health` (`IsDead = false`, `CurrentHealth = MaxHealth`), `EnemyMovement` speed, and `EnemyContactDamage` every spawn (with a `Start()` fallback for scene-placed enemies).
  - `EnemyMovement` and `EnemyVisualController` reset velocity, rotation, and animator parameters (`Speed`, `RunSpeedMultiplier`) on spawn/return.
- **Projectiles (`MagicMissileWeapon` / `Projectile`):**
  - `Projectile` replaces `Destroy(gameObject, lifetime)` with an `Update()` countdown (`lifeTimer`) and resets `hasHit`, velocity, and angular velocity on return.
- **Experience Gems (`EnemyDeath` / `ExperienceGem`):**
  - `ExperienceGem` resets `isCollected` and `currentSpeed` on spawn/return and acquires `ExperienceCollector` from `PlayerRegistry`.
- **VFX (`MagicMissileVFX` via `PoolManager.SpawnVfx`):**
  - `PooledParticleEffect` forces `ParticleSystemStopAction.None` on awake (preventing Unity from destroying pooled VFX objects whose prefab specifies `StopAction.Destroy`), replays all child systems on spawn, and returns to the pool once `!IsAlive(true)`.
- **SFX (`MagicMissileImpactSfx` via `DestroyAfterTime`):**
  - `DestroyAfterTime` implements `IPoolable`, runs a countdown in `Update()` from `OnEnable()`, replays `AudioSource` (`playOnAwake`) on spawn, stops on return, and despawns via `PoolManager.Despawn(gameObject)`.

---

## 3. Registries (`PlayerRegistry` & `EnemyRegistry`)

- **`PlayerRegistry`:** Attached to `Player` in `Game.unity` (with a one-time `FindGameObjectWithTag("Player")` fallback if accessed before `Awake()`). Eliminates per-spawn tag searches in `EnemyMovement` and `ExperienceGem`.
- **`EnemyRegistry`:** Maintains a `List<Health>` + `Dictionary<Health, int>` for O(1) swap-remove registration. `EnemyInitializer` registers on `OnEnable()` and unregisters immediately on `Health.OnDied` and `OnDisable()`, preventing `EnemyTargeting` from targeting dead/pooled enemies and removing `FindGameObjectsWithTag("Enemy")` allocations.

---

## 4. Scene & Prefab Wiring Notes

- **`ArenaBounds` (`Game.unity`):** Added to `Arena` (`&1800816988`, Transform at `0, 0, 0`) with `size = (72, 72)`, `cornerRadius = 8`, `spawnMargin = 1.5` (fitting inside the `~74x74` bounding walls) and assigned to `EnemySpawner.arenaBounds`.
- **`PlayerMovement` (`Game.unity`):** Wired `inputActions` to `Assets/InputSystem_Actions.inputactions` (`guid: 052faaac586de48259a63d0c4782560b`) with fallback to `InputSystem.actions` and `Keyboard.current` WASD/Arrows.
- **`Enemy_Runner.prefab`:** Added child `AudioSource` configured with `EnemyFootsteps_ARC` (`guid: 09b78b213b7ab5b44bdc2abd49392f20`) and wired `AnimationFootstepEvents.footstepSource`.
- **`PlayerExperience` Balance:** `Game.unity` keeps `startingExperienceToNextLevel: 1` as authored in the original scene (`fedb37f`).

---

## 5. Pending Unity Editor Verification

Because Unity `6000.5.8f1` is not installed on the current workstation, the following checks must be run upon opening the project in Unity Editor:
1. Verify zero C# compiler errors/warnings in Console.
2. Open `Assets/Scenes/Game.unity` and inspect `Arena` (`ArenaBounds`), `EnemySpawner`, `Player` (`PlayerRegistry`, `PlayerMovement`), and `Enemy_Runner.prefab` for valid Inspector references.
3. Run Play Mode tests: WASD/Arrow/Gamepad movement, enemy spawning inside arena walls, pooled Magic Missile & Orbiting Blades combat, VFX/SFX replay, XP gem pickup & Level-Up pause/resume, Runner footsteps, Game Over pause & Restart scene reset.
4. Run a target platform build (`File -> Build Profiles / Build Settings`) to verify clean IL2CPP/Mono compilation.
