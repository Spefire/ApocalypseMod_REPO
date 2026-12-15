# Changelog

All notable changes to this project will be documented in this file.

The format is based on **Keep a Changelog**, and this project follows **Semantic Versioning**.

---

## [Unreleased]

### Removed
* Elites: enemies no longer carry a second mutation.

### Changed
* *Fast*: speed x2 (was x1.5).
* *Regenerating*: heals 5% of its health every second (was 4%).
* *Giant*: size x2 and health x2 (was x1.5 and +30%).
* *Mini*: size x0.5 and -25% health (was x0.6 and -30%).

## [0.3.0] - Apocalyptic events

### Added
* Events: each level has a 75% chance of one event, announced on screen.
* *Blood Moon*: red level, 3 extra enemies (1 easy, 1 medium, 1 hard), valuables worth 50% more.
* *Blackout*: waves of flickering then dead level lights.
* *Earthquake*: camera shake, jumping valuables and a brown-yellow fog.
* *Meteor Shower*: meteors with a red warning light and a small explosion.
* *Wild Gravity*: floating objects, low gravity for players and a blue-white fog.
* `DebugEvent` setting to force an event when `DebugMode` is on; with `DebugMode`, waves use a 30 s calm, 5 s warning and 25 s active phase.
* Events come in waves: 2 min first calm, 5 min between waves, 5 s warning, 2 min active.
* Host config to turn off all mutations (`EnableMutations`) or each one individually, and all events (`EnableEvents`) or each one individually.
* French translation of the event names and warnings.

### Changed
* `DebugMode` also triggers an event on every level.

## [0.2.0] - Sizes and elites

### Added
* *Giant*: size x1.5 and +30% health.
* *Mini*: size x0.6, +25% speed and -30% health.
* Weighted mutation pool (Fast 3, Regenerating 2, Golden 1, Giant 2, Mini 2).
* Elites: 20% of mutated enemies carry a second mutation (Giant and Mini never combine).
* French translation of the mutation names.

### Changed
* The size of Giant and Mini enemies is synced to players who have the mod.

## [0.1.0] - First prototype

### Added
* Enemy mutations: each enemy has a 25% chance to be mutated once per level.
* *Fast*: +50% movement speed.
* *Regenerating*: heals 4% of its health every second.
* *Golden*: +50% health and one extra valuable dropped on death.
* Mutation shown next to the enemy name in the grab UI (e.g. "Gnome (FAST)") for players who have the mod.
* `EnableMod` and `DebugMode` (mutates every enemy) settings.
