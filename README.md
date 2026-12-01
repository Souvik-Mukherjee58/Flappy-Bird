# Flappy Bird (Unity) 🐦

A 2D endless flyer built in Unity, titled **Feather Flight** in-game. Tap to flap, slip through the gaps between pipes, collect coins and power-ups, and spend your coins in the shop on new birds, trails and places to fly.

## Screenshots

### Main Menu
![Main Menu](<img width="882" height="462" alt="Screenshot 2026-12-01 115055" src="https://github.com/user-attachments/assets/8ca202d4-2e41-4c1f-ba0c-c8a33210182f" />
)

### Gameplay
![Gameplay](<img width="876" height="467" alt="Screenshot 2026-12-01 115324" src="https://github.com/user-attachments/assets/f39d153c-4fc8-43b7-880f-74a0ebb51d97" />
)

### Pause Menu
![Pause Menu](<img width="877" height="467" alt="Screenshot 2026-12-01 115249" src="https://github.com/user-attachments/assets/dc49c957-5c49-4b3b-9747-7f39bd0821ca" />
)

### Game Over
![Game Over](<img width="875" height="468" alt="Screenshot 2026-12-01 115433" src="https://github.com/user-attachments/assets/93dac41f-d503-44e4-83b6-93f87f496c84" />
)

### Shop
![Shop](<img width="881" height="467" alt="Screenshot 2026-12-01 115503" src="https://github.com/user-attachments/assets/57257294-a908-4761-9518-08de6c45bec6" />
)

### Bird Skins
![Bird Skins](<img width="562" height="263" alt="Screenshot 2026-12-01 115540" src="https://github.com/user-attachments/assets/3ba00d66-9837-4d60-90ff-feccd84219bc" />
)

### Trails
![Trails](<img width="547" height="257" alt="Screenshot 2026-12-01 115607" src="https://github.com/user-attachments/assets/fc5db27e-3759-4156-9f2e-9c7e0440ffcf" />
)

### Places
![Places](<img width="648" height="270" alt="Screenshot 2026-12-01 115803" src="https://github.com/user-attachments/assets/d27d03f6-5d67-4b57-ae16-68d290427235" />
)

### Settings
![Settings](<img width="876" height="470" alt="Screenshot 2026-12-01 115833" src="https://github.com/user-attachments/assets/bad0504e-cc5d-4b6d-b585-9669dbd82ac2" />
)

## Features

- **Core gameplay**: one-tap flapping, gravity-based physics, and pipes that spawn faster as your speed rises. At higher scores some pipes slide up and down.
- **Scoring**: points for each pipe you pass, a saved high score, and medals on the Game Over screen.
- **Collectibles and power-ups**: coins float between the pipes, along with three power-ups:
  - **Shield**: survive one hit
  - **Slow motion**: slows the game down for a while
  - **Coin magnet**: pulls nearby coins towards you
- **Continue with keys**: after a crash, spend keys to keep your score and carry on. Each continue in a run costs more than the last (1, 2, 4…). New players start with 2 keys, and rare keys also float between the pipes.
- **Shop**: coins persist between runs and unlock:
  - **10 bird skins**: Sunny, Coral, Sky, Mint, Lavender, Tangerine, Bubblegum, Snow, Ruby, Rainbow
  - **7 particle trails**: Smoke, Sparkle, Bubbles, Leaves, Hearts, Fire, Rainbow
  - **7 places**: Classic, Forest, Mountains, Desert, Ocean, City, Candy, each with its own sky, ground and parallax background
  - **Keys**: 1 key for 30 coins, or 5 keys for 130 coins
- **Settings**: volume slider, sound on/off toggle, and a button to reset your best score.
- **Auto-pause**: the game pauses itself if you switch to another app or window mid-run.
- **Day/night cycle**: the sky shifts from day to sunset to night as your score climbs.
- **Juice**: screen shake, flashes, score pops and fade transitions.
- **Sound generated in code**: every sound effect is synthesised at runtime, so the project has no audio files.
- **Responsive layout**: the HUD and pipe spawning adapt to landscape, portrait and ultrawide screens.

## Controls

| Action | Input |
| --- | --- |
| Flap | `Space`, left mouse click or tap |
| Pause / resume | `Esc`, `P` or the on-screen Pause button |

## Getting Started

### Requirements

- **Unity 2021.3.5f1 (LTS)**. Other 2021.3.x versions should also work.
- Packages are restored automatically from [`Packages/manifest.json`](Packages/manifest.json) (2D feature set, TextMesh Pro, uGUI).

### Open and Play

1. Clone the repository:

   ```bash
   git clone https://github.com/Souvik-Mukherjee58/Flappy-Bird.git
   ```
2. In **Unity Hub**, choose **Add project from disk** and select the cloned folder.
3. Open the project with Unity 2021.3.5f1. The first import rebuilds the `Library/` folder, which can take a few minutes.
4. Open `Assets/Scenes/GameScreen.unity` and press **Play**.

### Build

Go to **File → Build Settings**, check that `Scenes/GameScreen` is in the list, pick a target platform and click **Build**.

## Project Structure

```text
Assets/
├── Prefabs/          Pipe prefab (top and bottom pipe with a scoring trigger)
├── Resources/Skins/  Purchasable bird skins (body + wing up/down sprites)
├── Scenes/           GameScreen.unity, the single game scene
├── Scripts/          All gameplay code
├── Sprites/          Default bird, pipe and cloud art
└── TextMesh Pro/     TextMesh Pro resources

Packages/             Unity package manifest and lock file
ProjectSettings/      Unity project, physics, input, graphics and quality settings
Screenshots/          Game screenshots for this README
```

### Scripts

| Script | Responsibility |
| --- | --- |
| `BirdScript` | Player input, flapping, wing animation, collisions, skins |
| `LogicScript` | Game state, scoring, high score, Game Over and continue flow |
| `PipeSpawnScript` | Spawns pipes, collectibles and moving pipes as difficulty rises |
| `PipeMoveScript` | Scrolls pipes left and removes them off-screen |
| `PipeMiddleScript` | Scoring trigger in the gap between pipes |
| `PipeOscillateScript` | Moves some pipes up and down at higher scores |
| `CollectibleScript` | Coins and power-up pickups |
| `PowerUpScript` | Shield, slow motion and coin magnet effects |
| `GameUI` | HUD, pause screen, main menu, shop and Game Over extras |
| `SaveData` | Saved wallet (coins and keys), settings, unlocks and skin catalogue |
| `ThemeScript` | Place catalogue and procedurally drawn parallax backgrounds |
| `GroundScript` | Procedurally drawn scrolling ground |
| `CloudScript` | Drifting background clouds |
| `DayNightScript` | Sky colour cycle driven by score |
| `TrailScript` | Trail catalogue and particle trails behind the bird |
| `EffectsScript` | Screen shake, flash, score pop and fades |
| `SoundScript` | Sound effects synthesised in code |
| `SpriteFactory` | Coins, power-ups, medals, keys and other sprites drawn in code |

## Saved Data

Progress is stored locally with Unity `PlayerPrefs`: high score, coins, keys, owned and equipped items, and sound settings.

## Built With

- [Unity](https://unity.com/) 2021.3 LTS
- C#
- TextMesh Pro

## License

The game's code and art are released under the [MIT License](LICENSE). TextMesh Pro's bundled resources keep their own licenses: the LiberationSans font is under the SIL Open Font License (see `Assets/TextMesh Pro/Fonts`), and the EmojiOne sprites carry their own attribution (see `Assets/TextMesh Pro/Sprites`).
