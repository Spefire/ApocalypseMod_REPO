# ApocalypseMod - Plan

Resume here: read this file, then `.github/copilot-instructions.md` (conventions, build, decompile). Update the checkboxes and "Current state" as work progresses.

## Vision
Make R.E.P.O. more complex but **fun and chaotic** (casual tone): dangers are spectacular, readable and fair, never punitive. Every danger announces itself and pays off (loot, score).

## Decisions
- v1 pillars: **apocalyptic events**, **enemy mutations/elites**, **dynamic pressure** (horde, cursed items).
- Risk contracts ("Heat") are out of v1; candidate for v2.
- Fully independent from RPGSkillsMod (compatible, no dependency).
- Every player is expected to have the mod, but only the **host is required**: the host decides and simulates, modded clients get visuals via RPC.
- Balance values are code constants (see conventions). Presets (Casual / Chaos) only if really needed.
- English everywhere; French localization is limited to the mutation and event names (`Localization.cs`, `Loc.Tr`, same pattern as RPGSkillsMod).

## Current state: v0.3.0 (prototype, builds, NOT tested in game)
Implemented in `Events/`:
- `EventDirector`: the host rolls lazily once per `LevelGenerator` (75% chance, uniform pick; `DebugMode` forces an event, `DebugEvent` picks which). A postfix on `SemiFunc.OnLevelGenDone` sends `EventRelay.StartEvent(type, seed)`; `EventRelay` (on every `PlayerAvatar`) sends `StartEventRPC` from the host avatar to modded players (host included) and adds the matching `EventBehaviour`.
- `EventBehaviour`: base component; announces in `UIBigMessage` once the game state is `Main`, then runs calm -> warning (`UIFocusText`) -> active phases with fixed durations in `EventInfo` (Blood Moon is permanent). Everything stops when `RoundDirector.allExtractionPointsCompleted`. `Tick` runs in `LateUpdate`.
- **Blood Moon**: red `EnvironmentDirector` ambient/fog overrides; host patches `EnemyDirector.AmountSetup` (3 extra `PickEnemies`, one per difficulty, + `totalAmount`) and `ValuableObject.DollarValueSetLogic` (x1.5 before it is synced).
- **Blackout**: each client snapshots `LightManager.propLights` / `propEmissions` (`levelLight` only) and forces intensity 0 / black emission in `LateUpdate` (flicker during the warning), restores afterwards.
- **Earthquake**: client camera shake and brown-yellow ambient/fog (`EventBehaviour.Tint`, warning included); host kicks valuables every 0.3 s with `OverrideIndestructible`.
- **Wild Gravity**: blue-white ambient/fog (`Tint`, warning included); host `OverrideZeroGravity/Drag/AngularDrag` on every `PhysGrabObject` (not enemies) plus an initial lift; clients `PlayerController.AntiGravity`.
- **Meteor Shower**: host picks impact points near modded players (ground raycast, line of sight) and sends `MeteorRPC`; every client builds a `MeteorStrike` (red pulsing light, falling light) and spawns the explosion through a `ParticleScriptExplosion` whose preset comes from the `Items/Item Grenade Explosive` prefab. Each client hurts its own player (`HurtCollider` rule), enemies are hurt on the host.

Implemented in `Mutations/` (v0.1.0 - v0.2.0):
- `MutationType` is a `[Flags]` enum: an enemy carries a single mutation. `MutationInfo` holds the weighted roll (Fast 3, Regenerating 2, Golden 1, Giant 2, Mini 2), the combined health/speed/scale multipliers and the (translated) labels.
- `MutationDirector` + patches on `EnemyParent.Awake` (adds `EnemyMutation` and `MutationRelay`) and `EnemyParent.SpawnRPC` (host rolls once per enemy, 25%, re-syncs the mutation mask on every respawn).
- `MutationRelay`: host -> modded players RPC `SetMutationRPC` (mask; the host receives it too), which also calls `EnemyMutation.ApplyScale`. `MutationNamePatch` (prefix on `ItemInfoUI.ItemInfoText`, enemy case) appends "(MUTATION)" or "(MUT/MUT)" to the enemy name shown when grabbing it, found via `PhysGrabber.grabbedPhysGrabObject`.
- **Giant / Mini**: `EnemyMutation.ApplyScale` multiplies the local scale of the `Enemy` and `EnemyRigidbody` transforms (original scales are remembered); health is scaled once at roll. Mini also gets a speed multiplier through the Fast patches.
- **Fast**: prefixes on `EnemyNavMeshAgent.OverrideAgent` / `UpdateAgent` multiply speed and acceleration by 2.
- **Regenerating**: host heals 5% max health per second via `EnemyHealth.Heal` (capped, only while alive and active).
- **Golden**: `EnemyHealth.health` x1.5 at roll (through `MutationInfo.HealthMultiplier`); postfix on `EnemyParent.Despawn` spawns one extra valuable (tier above vanilla) on death, mirroring the vanilla drop conditions.
- `ModNetwork` (player property announce, `HasMod`, `RpcToModdedPlayers`), `package.ps1`, wiki/README/CHANGELOG, placeholder `icon.png` (replace it).

### First thing to do next: in-game verification of v0.1.0 and v0.2.0
Use `DebugMode = true` (every enemy mutated) and check, in solo then with a friend (host with mod, client with and without mod):
- [ ] The mod loads, no Harmony patch error in the BepInEx log (patch targets were verified by decompiling, but never run).
- [ ] Grab UI name: "Name (MUTATION)" shows when grabbing a mutated enemy (including with a modded client), fits on screen at font size 30, vanilla name unchanged for non-mutated enemies; the prefix finds the enemy through `PhysGrabber.grabbedPhysGrabObject` (internal, via `Traverse`).
- [ ] Fast: enemy visibly faster in roam AND chase. Known gaps: `EnemyNavMeshAgent.Update` resets `Agent.speed = DefaultSpeed` when an override timer ends (base speed, unboosted); `EnemyGnome` writes `Agent.speed = DefaultSpeed` directly; `EnemySnatcher` writes `agent.speed` directly (horse). If needed, postfix `EnemyNavMeshAgent.Update` or scale `DefaultSpeed` via `Traverse`.
- [ ] Regenerating: heals after damage, green flash is not too noisy (`Heal` sends an RPC each tick), no healing of dead enemies.
- [ ] Golden: extra valuable drops exactly once per death (guard: `EnemyMutation.BonusDropped`, reset at each spawn), only when the vanilla drop conditions hold (`valuableSpawnTimer > 0`), correct position/tier.
- [ ] Late joiners miss mutations already sent (RPC is sent at each respawn only): acceptable or add a resync on join.
- [ ] Enemies that should not mutate (multi-part, bosses, special spawners): decide an exclusion list.
- [ ] Giant / Mini (new in 0.2.0): the scale is applied to the `Enemy` and `EnemyRigidbody` transforms because the prefab hierarchy was not inspected. Check that the visuals and hitbox really resize on several enemy types, that Mini does not float / Giant does not sink (the rigidbody pivot is scaled too), that navigation and attacks still work. Fallback: scale only the visual child (add a hierarchy dump in `DebugMode` to find it).
- [ ] Labels: "Name (MUT)" fits on screen at font size 30; French names display with accents (`Loc`, game set to French).

### Verification of v0.3.0 events (`DebugMode = true`, `DebugEvent` set to each event in turn)
- [ ] The relay RPC reaches clients (the `PlayerAvatar` of the host exists on clients when `OnLevelGenDone` runs on the host); announcement text/emoji `{!}` displays.
- [ ] Blood Moon: red tint visible (the `EnvironmentDirector` overrides may need a stronger color), 3 more enemies than usual, valuable values and the haul goal are higher on host and clients.
- [ ] Blackout: lights and emissions go dark and come back exactly to normal (halos, light culling, fade-in), flashlights/truck lights unaffected, level still playable.
- [ ] Earthquake: shake strength is comfortable, valuables jump without breaking or falling out of the map; grabbed objects are skipped.
- [ ] Wild Gravity: objects float and fall back safely, the cart and players behave, `AntiGravity` really lets players float (otherwise add an upward force).
- [ ] Meteor Shower: the explosion preset is found (`Items/Item Grenade Explosive`), sound and damage are fair (10 player / 20 enemy), no meteor lands behind walls, a client without the mod sees nothing and is not hurt.
- [ ] Late joiners miss the current event (accepted); events end when all extraction points are completed.
- [ ] Phase timings drift slightly between host and clients (seeded schedule + local timers): check it is not noticeable.

## Roadmap

### v0.2 - More mutations (host-side, low risk)
Done in 0.2.0: Giant / Mini, weights and elites (second mutation), French localization of the mutation names.
- [ ] **Explosive**: fireworks/explosion on death. `ParticleScriptExplosion.Spawn(position, size, damage, enemyDamage, ...)` needs an instance with an `explosionPreset` (none guaranteed in the scene); alternative proven in RPGSkillsMod `KaboumRelay`: `PhotonNetwork.InstantiateRoomObject("Items/Item Grenade Explosive", ...)`, `ItemGrenade.tickTime = 0`, `ItemToggle.ToggleItem(...)` (needs a non-null activator: check). Keep damage low (casual).
- [ ] Colored outline/tint instead of (or in addition to) text; HUD/chat announcement with `SemiFunc.UIFocusText(message, color, flashColor, time)` the first time a mutation is seen.

### v0.3 - Apocalyptic events (done in 0.3.0, see Current state)
Blood Moon, Blackout, Earthquake, Meteor Shower, Wild Gravity and the event director (75% per level, `DebugMode` / `DebugEvent`) are implemented; in-game verification is pending.
- [ ] Ideas: players tumble during the Earthquake, event resync for late joiners, more event variety (e.g. Fog, Storm).

### v0.4 - Dynamic pressure
- [ ] **Progressive horde**: tension rises with collected value; HUD gauge announces the next wave. Hooks: `RoundDirector` (`currentHaul`, `haulGoal`, `extractionPoints*`, `extractionPointActive`), `EnemyDirector.SetInvestigate(position, radius)`, `EnemyDirector.enemiesSpawned`, `EnemySpawn*`.
- [ ] **Cursed items**: valuable x2 but attracts enemies (periodic `SetInvestigate`) or gets heavier over time. Hooks: `ValuableObject`, `PhysGrabObject`.
- [ ] **Contested extraction**: holding an `ExtractionPoint` can trigger a wave.
- [ ] More dramatic end-of-level / extraction moments.

### v0.5+ / ideas
- Forced cooperation (two-player doors, heavy objects, `PhysGrabCart`), dead players as "ghosts" triggering traps (`TrapDirector`).
- Risk contracts ("Heat") picked at the truck (`TruckScreen`), global Apocalypse levels.
- Presets (Casual / Chaos), compatibility check with RPGSkillsMod and other enemy mods.

## Release checklist (per version)
1. Bump `manifest.json`, `Plugin.cs`, `Properties/AssemblyInfo.cs`, `README.md`.
2. Update `CHANGELOG.md`, `wiki/`, and the "Current state" section here.
3. Build Release, run `.\package.ps1`, test the zip in game.
4. Commit on a version branch, tag, publish on Thunderstore (page and GitHub repo `Spefire/ApocalypseMod_REPO` still to create).

## Technical notes
- Everything below `Assembly-CSharp` is accessible only if `public`; many enemy members are `internal` (`Enemy.Health`, `Enemy.NavMeshAgent`, `EnemyHealth.healthCurrent`, `EnemyNavMeshAgent.DefaultSpeed`, `EnemyParent.Spawned`...). Use `GetComponentInChildren<EnemyHealth>()` style access or `Traverse`.
- Enemy AI and navmesh only run on the host (`EnemyNavMeshAgent.Awake` disables the agent on clients), which is why gameplay mutations need no sync.
- `EnemyParent.SpawnRPC` runs on every respawn (not only the first), `Despawn` is host-only; both are `PunRPC`/host paths patched with plain Harmony prefix/postfix.
- Vanilla enemy loot: `EnemyParent.Despawn` spawns `AssetManager.instance.enemyValuableSmall/Medium/Big` (by `difficulty`) at `Enemy.CustomValuableSpawnTransform ?? CenterTransform`, once per death, capped by `EnemyHealth.spawnValuableMax`.
- RPG relays attach to a game object in an `Awake` postfix, before any RPC can reach it (same pattern as RPGSkillsMod).

## Open questions
- GitHub repo and Thunderstore page names (`ApocalypseMod_REPO` assumed in `manifest.json` / README).
- Final icon and screenshots.
- Should mutated enemies be excluded from some enemy types (bosses, special spawners)?
