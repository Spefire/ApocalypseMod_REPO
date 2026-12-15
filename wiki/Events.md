# Events

Each level has a 75% chance of an apocalyptic event, picked by the host. The event is announced on screen when the level starts. Events stop once every extraction point is done.

| Event | What happens |
|---|---|
| **Blood Moon** | The whole level is tinted red, 3 extra enemies spawn (1 of each difficulty) and every valuable is worth 50% more |
| **Blackout** | Level lights flicker, then go out, repeatedly |
| **Earthquake** | The camera shakes under a brown-yellow fog and valuables jump around (they cannot break during the quake) |
| **Meteor Shower** | Meteors fall near players: a red light marks the impact, then a small explosion hurts players and enemies |
| **Wild Gravity** | Objects float and players get low gravity under a blue-white fog; objects cannot break while landing |

Blackout, Earthquake, Meteor Shower and Wild Gravity come in waves: a first calm period of 2 min, a 5 s warning, then a 2 min active phase. Each following wave starts after a 5 min calm period.

## Multiplayer

- The host decides the event and simulates objects, enemies and meteors.
- Players with the mod see the lights, shakes, meteors and low gravity. Players without the mod only see what the game replicates (objects, enemies, valuable values).
- Players who join after the level started miss the event.

## Configuration

Only the host's config matters. `EnableEvents` turns every event off; `BloodMoon`, `Blackout`, `Earthquake`, `MeteorShower` and `WildGravity` turn each one off individually (the chance per level stays 75% while at least one is enabled).

With `DebugMode` on, an event happens on every level (waves are fixed at 30 s calm, 5 s warning, 25 s active). `DebugEvent` forces a specific one, even a disabled one; `None` picks randomly among the enabled ones.
