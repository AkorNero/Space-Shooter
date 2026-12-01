# Space Shooter

Space Shooter is a 2D arcade game I built with Unity and C#. You fly a ship, shoot down enemies, dodge their lasers and collect power-ups. You can play alone and try to beat your best score, or share a keyboard with a second player on Windows. The game's title screen calls it **Galaxy Shooter**.

![Galaxy Shooter main menu with single mode, co-op mode and quit buttons](docs/screenshots/main-menu.png)

## Download and play

| Platform | Download | How to play |
|---|---|---|
| Windows | [SpaceShooter-Windows.zip](https://github.com/AkorNero/Space-Shooter/releases/latest/download/SpaceShooter-Windows.zip) | Extract the whole zip, then run `gameDevUnity.exe` |
| Android | [SpaceShooter-Android.apk](https://github.com/AkorNero/Space-Shooter/releases/latest/download/SpaceShooter-Android.apk) | Open the APK on your phone and allow the installation if asked |

The Android build is 32-bit only (ARMv7), so it does not run on phones that only support 64-bit apps. Co-op mode is only available on Windows.

## Technologies

- **Unity 2020.1.5f1**: game engine
- **C#**: gameplay, spawning, scoring and menus
- **Unity 2D physics**: trigger collisions for lasers, enemies, the asteroid and power-ups
- **Unity UI**: menus, scores, lives and game-over screens
- **Unity Animator**: ship turns, damage, explosions, power-ups and the pause menu
- **Post Processing 2.3.0**: bloom, colour grading and vignette
- **Unity Standard Assets (CrossPlatformInput)**: on-screen joystick and fire button on Android

## Features

### Game modes

| Single player | Co-op (Windows) |
|---|---|
| ![Single-player game with the ship below the opening asteroid](docs/screenshots/single-player.png) | ![Co-op game with a blue ship and a yellow ship](docs/screenshots/co-op.png) |
| Survive, score points and try to beat your saved best score. | Two players share the screen, each with their own lives and score. When either ship is destroyed, the game ends and the higher score wins. Equal scores are a draw. |

### Gameplay

Shoot the asteroid to start the game. Enemies and power-ups begin to appear a few seconds later.

![The opening asteroid exploding above the player's ship](docs/screenshots/asteroid-explosion.png)

- Each ship has three lives and shows visible damage as it gets hit.
- Each enemy hit by a player's laser is worth 10 to 20 points.
- Enemies fire back and return to the top if they get past you.
- Flying off one side of the screen brings you back on the other.
- The game has background music and sound effects for lasers, explosions and power-ups.

### Power-ups

Fly into a power-up to collect it.

| Power-up | Pick-up | Effect |
|---|---|---|
| **Triple shot**: fires three lasers at once for 5 seconds | ![Green triple shot power-up](docs/screenshots/powerup-triple-shot.png) | ![Ship firing three lasers](docs/screenshots/triple-shot-active.png) |
| **Shield**: blocks one hit, with no time limit | ![Blue shield power-up](docs/screenshots/powerup-shield.png) | ![Ship surrounded by a blue shield](docs/screenshots/shield-active.png) |
| **Speed**: makes the ship faster for the rest of the game | ![Red speed power-up falling towards a shielded ship](docs/screenshots/powerup-speed.png) | The ship moves faster, but looks the same |

### Pause menu

![Pause menu with main menu and resume buttons](docs/screenshots/pause-menu.png)

### Game over

| Single player | Co-op |
|---|---|
| ![Single-player game-over screen with the score and best score](docs/screenshots/game-over-single.png) | ![Co-op game-over screen showing player 2 as the winner](docs/screenshots/game-over-co-op.png) |

## Keyboard shortcuts

These are the Windows controls. In single-player mode, use the Player 1 keys.

| Key | Action |
|---|---|
| `W` `A` `S` `D` | Move Player 1 |
| `Q` | Fire as Player 1 |
| Arrow keys | Move Player 2 (co-op) |
| `Space` | Fire as Player 2 (co-op) |
| `P` | Pause the game (click **Resume** to continue) |
| `R` | Restart after game over |
| `T` | Return to the main menu after game over |

On Android, use the on-screen joystick to move and the on-screen button to fire.

## The process

1. I split the game into small scripts for the player, enemies, lasers, power-ups, spawning, interface and game state.
2. I made separate scenes for the main menu, single-player mode and co-op mode. Both game modes use the same player script, with settings for Player 1 and Player 2.
3. I made the Windows build first, with keyboard controls for both modes.
4. I then made the Android version. It uses touch controls and hides the co-op button, while sharing its gameplay code with the Windows version.

## What I learned

- **Keeping co-op scores separate:** each laser is named after the player who fired it, so the enemy it hits knows who should get the points. Triple-shot lasers need to be named one by one.
- **Animating a paused game:** pausing sets `Time.timeScale` to `0`, which also stops normal animations. The pause menu's Animator uses unscaled time so it can still play.
- **Supporting two platforms:** compiler directives such as `#if UNITY_ANDROID` let one player script handle both touch and keyboard controls.
- **Saving the best score:** `PlayerPrefs` keeps the single-player best score after the game is closed.

## How it can be improved

- Return the ship to normal speed when the 5-second speed boost timer ends.
- Make the game harder over time. Enemies currently appear every five seconds throughout the game.
- Add touch buttons to pause, restart and return to the main menu on Android. These shortcuts currently need a keyboard, and the game-over screen still shows the `R` and `T` keys.
- Add a 64-bit Android build (ARM64) for newer phones.
- Let `P` resume the game as well as pause it.
- Use the same name for the game on the title screen, the Windows app and this repository.

## Running the project

You need [Unity 2020.1.5f1](https://unity.com/releases/editor/archive). To build for Android, also install Unity's Android Build Support.

1. Clone the repository:

   ```bash
   git clone https://github.com/AkorNero/Space-Shooter.git
   ```

2. In Unity Hub, add the `Space-Shooter` folder and open it with Unity 2020.1.5f1. The first launch takes longer while Unity imports the project.
3. Go to **File > Build Settings** and select your platform. Check that the scenes are in this order, because the game loads them by number:

   | Number | Scene | Needed for |
   |---|---|---|
   | 0 | `Assets/Scenes/mainmenu.unity` | Windows and Android |
   | 1 | `Assets/Scenes/SINGLE.unity` | Windows and Android |
   | 2 | `Assets/Scenes/CO-OP.unity` | Windows only |

   `CO-OP.unity` is not in the saved scene list. For Windows, open that scene and click **Add Open Scenes**, or co-op mode will not load.

4. Open `Assets/Scenes/mainmenu.unity` and press **Play**. To create your own build, use **File > Build Settings > Build**.

The project does not include automated tests. The playable builds are shared through [GitHub Releases](https://github.com/AkorNero/Space-Shooter/releases).
