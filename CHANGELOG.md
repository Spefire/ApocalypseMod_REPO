# Changelog

All notable changes to this project will be documented in this file.

The format is based on **Keep a Changelog**, and this project follows **Semantic Versioning**.

---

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
