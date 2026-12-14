# Events

Each level has a 50% chance of an apocalyptic event, picked by the host. The event is announced on screen when the level starts. Events stop once every extraction point is done.

| Event | What happens |
|---|---|
| **Blood Moon** | The whole level is tinted red, 3 extra enemies spawn and every valuable is worth 50% more |
| **Blackout** | Level lights flicker, then go out for 15-25 s, repeatedly |
| **Earthquake** | The camera shakes and valuables jump around (they cannot break during the quake) |
| **Meteor Shower** | Meteors fall near players for 20-30 s: a red light marks the impact, then a small explosion hurts players and enemies |
| **Wild Gravity** | Objects float and players get low gravity for 15-25 s; objects cannot break while landing |

Blackout, Earthquake, Meteor Shower and Wild Gravity come in waves: a calm period (40-90 s), a 3 s warning, then the active phase.

## Multiplayer

- The host decides the event and simulates objects, enemies and meteors.
- Players with the mod see the lights, shakes, meteors and low gravity. Players without the mod only see what the game replicates (objects, enemies, valuable values).
- Players who join after the level started miss the event.

## Configuration

Only the host's config matters. `EnableEvents` turns every event off; `BloodMoon`, `Blackout`, `Earthquake`, `MeteorShower` and `WildGravity` turn each one off individually (the chance per level stays 50% while at least one is enabled).

With `DebugMode` on, an event happens on every level (waves start after 5 s). `DebugEvent` forces a specific one, even a disabled one; `None` picks randomly among the enabled ones.
