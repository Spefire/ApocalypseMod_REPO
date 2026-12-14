# Mutations

Each enemy has a 25% chance to be mutated once per level. A mutation stays with the enemy every time it respawns. The host decides; players with the mod see the mutation next to the enemy name when they grab it (e.g. "Gnome (FAST)"), translated in French when the game is in French.

| Mutation | Effect | Weight |
|---|---|---|
| **Fast** | Movement speed x1.5 | 3 |
| **Regenerating** | Heals 4% of its max health every second | 2 |
| **Golden** | Health x1.5, drops one extra valuable (one tier above the usual) on death | 1 |
| **Giant** | Size x1.5, health x1.3 | 2 |
| **Mini** | Size x0.6, speed x1.25, health x0.7 | 2 |

The weight is the relative chance of a mutation being picked.

## Elites

A mutated enemy has a 20% chance to be an elite and carry a second mutation, shown as "Gnome (FAST/GOLD.)". Effects stack (an elite Mini/Fast moves x1.875 faster). Giant and Mini never combine.

`DebugMode` mutates every enemy.

## Configuration

Only the host's config matters. `EnableMutations` turns every mutation off; `Fast`, `Regenerating`, `Golden`, `Giant` and `Mini` turn each one off individually. Disabled mutations are never picked, including for elites.
