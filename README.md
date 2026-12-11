# Capsule Run

Guide the blue capsule across the arena with WASD and reach the gold tile. Red cubes take away health and green spheres restore it. Press R to restart.

| Exam role | Implementation |
| --- | --- |
| Main character | PlayerController reads the keyboard and moves the player. Start gets its Rigidbody and creates its stats using the starting health set in the Inspector. |
| Protected value | CharacterStats.Health uses a setter with two checks: below zero and above MaxHealth. IsAlive returns Health > 0. |
| Decreases health | DamageTrap deals 20 damage on entering a red cube. |
| Increases health | HealthPickup restores up to 25 health on entering a green sphere and disappears after healing. |
| Data class | CharacterStats is a plain C# class with private fields and a parameterized constructor. PlayerController creates it with new CharacterStats(startingHealth). |

Open Assets/Scenes/Arena.unity in Unity 6000.3.5f2 and press Play. Hold D from the starting point to pass through the first trap (100 to 80 HP), then the pickup (back to 100 HP).
