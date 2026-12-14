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
- English everywhere; French localization is limited to the mutation names (`Localization.cs`, `Loc.Tr`, same pattern as RPGSkillsMod).

## Current state: v0.2.0 (prototype, builds, NOT tested in game)
Implemented in `Mutations/`:
- `MutationType` is a `[Flags]` enum: an enemy carries one mutation, or two for an elite (20% of mutated enemies; Giant and Mini exclusive). `MutationInfo` holds the weighted roll (Fast 3, Regenerating 2, Golden 1, Giant 2, Mini 2), the combined health/speed/scale multipliers and the (translated) labels.
- `MutationDirector` + patches on `EnemyParent.Awake` (adds `EnemyMutation` and `MutationRelay`) and `EnemyParent.SpawnRPC` (host rolls once per enemy, 25%, re-syncs the mutation mask on every respawn).
- `MutationRelay`: host -> modded players RPC `SetMutationRPC` (mask; the host receives it too), which also calls `EnemyMutation.ApplyScale`. `MutationNamePatch` (prefix on `ItemInfoUI.ItemInfoText`, enemy case) appends "(MUTATION)" or "(MUT/MUT)" to the enemy name shown when grabbing it, found via `PhysGrabber.grabbedPhysGrabObject`.
- **Giant / Mini**: `EnemyMutation.ApplyScale` multiplies the local scale of the `Enemy` and `EnemyRigidbody` transforms (original scales are remembered); health is scaled once at roll. Mini also gets a speed multiplier through the Fast patches.
- **Fast**: prefixes on `EnemyNavMeshAgent.OverrideAgent` / `UpdateAgent` multiply speed and acceleration by 1.5.
- **Regenerating**: host heals 4% max health per second via `EnemyHealth.Heal` (capped, only while alive and active).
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
- [ ] Elites: "Name (A/B)" fits on screen at font size 30; stacked effects (e.g. Mini + Fast) feel fair; French names display with accents (`Loc`, game set to French).

## Roadmap

### v0.2 - More mutations (host-side, low risk)
Done in 0.2.0: Giant / Mini, weights and elites (second mutation), French localization of the mutation names.
- [ ] **Explosive**: fireworks/explosion on death. `ParticleScriptExplosion.Spawn(position, size, damage, enemyDamage, ...)` needs an instance with an `explosionPreset` (none guaranteed in the scene); alternative proven in RPGSkillsMod `KaboumRelay`: `PhotonNetwork.InstantiateRoomObject("Items/Item Grenade Explosive", ...)`, `ItemGrenade.tickTime = 0`, `ItemToggle.ToggleItem(...)` (needs a non-null activator: check). Keep damage low (casual).
- [ ] Colored outline/tint instead of (or in addition to) text; HUD/chat announcement with `SemiFunc.UIFocusText(message, color, flashColor, time)` the first time a mutation is seen.

### v0.3 - Apocalyptic events (one per level, announced on screen)
Announce with `SemiFunc.UIBigMessage(message, emoji, size, colorMain, colorFlash)`. Host picks the event from the level seed and broadcasts it through a `*Relay`.
- [ ] **Blackout**: waves of light cuts with flashes. Hooks to study: `LightManager` (`instance`, `UpdateInstant`, `PropLight` via `SemiFunc.LightAdd/Remove`), `EnvironmentDirector.OverrideAmbientColor/OverrideFogColor/OverrideFogDistance(...)`, `PostProcessing`.
- [ ] **Blood Moon**: faster/more enemies, higher valuable value. Hooks: `EnemyDirector` (spawn amount curves `amountCurve*`), `EnemyParent` timers (`SpawnedTimeMin/Max`, `DespawnedTimeMin/Max`, `DisableDecrease`, `SpawnedTimerSet`), `ValuableObject`.
- [ ] **Earthquake**: camera shakes (`SemiFunc.CameraShake*`, `GameDirector.CameraShake/CameraImpact`), players tumble (`PlayerTumble`, `Tumble*` RPCs - to investigate), objects jostle (`PhysGrabObject`).
- [ ] **Meteor Shower**: explosions with a ground shadow warning; same explosion question as Explosive; `HurtCollider`.
- [ ] **Wild Gravity**: intermittent zero gravity (the game already has `ItemOrbZeroGravity` / `ItemStaffZeroGravity` to inspect).
- [ ] Event director, config-free (constants), compatible with `DebugMode` (force a given event).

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
