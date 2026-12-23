# 2D character animation in Unity

A main character, an enemy and an environment, drawn by hand, animated frame by frame and playable in Unity. Final project for COSC 4348 Game Art and Animation, University of Houston, Spring 2026.

| Main character | Enemy |
|---|---|
| ![Main character](docs/art_main_character.png) | ![Enemy](docs/art_enemy.png) |

![Environment](docs/art_environment.png)

![Sprite frames](docs/art_sprites.png)

## Run it

Open the folder with **Unity 6000.4.4f1** and load `Assets/Soto_Irvin_Final main.unity`.

| | Player | Enemy |
|---|---|---|
| Move | A / D | J / L |
| Attack | S | K |

## What was done

- Drew idle, move and attack frames for both characters.
- Built the environment in two-point perspective.
- Set up animation clips and an Animator for each character, driven by an `isWalking` flag and an `attack` trigger.
- Wrote `PlayerController.cs` and `EnemyControlller.cs`: input is read in `Update`, movement is applied in `FixedUpdate`, and sprites turn by flipping their X scale.

## What I'd do next

- Merge the two controllers into one, with the keys as settings. They're almost the same code.
- Give the enemy simple AI instead of a second set of keys.
- Add hitboxes and health so attacks do something.
