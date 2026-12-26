# Abyss of the Jinn (*Les Profondeurs du Djinn*)

![Abyss of the Jinn Cover](Assets/AbyssOfTheJinn/Art/TitleBg.jpg)

A solo 2D underwater adventure & survival riddle game built with **Unity 6.7 LTS (URP 2D)** and **C#**.

---

## Gameplay Preview

### The Sea Jinn's 3-Riddle Trial
Reach each sunken treasure chest while outrunning the giant **Abyssal Leviathan** to awaken the **Sea Jinn** and answer at least **2 of 3 riddles** to banish the monster, unlock the treasure burst, and open the Escape Portal.

![Sea Jinn Riddle Trial](docs/screenshots/gameplay_jinn_trial.jpg)

### 3 Underwater Depths
| Depth 1: Sunlit Shipwreck (-30m) | Depth 2: Twilight Trench (-180m) | Depth 3: Sunken Palace (-500m) |
| :---: | :---: | :---: |
| ![Depth 1](Assets/AbyssOfTheJinn/Art/Bg_Shipwreck.jpg) | ![Depth 2](Assets/AbyssOfTheJinn/Art/Bg_Trench.jpg) | ![Depth 3](Assets/AbyssOfTheJinn/Art/Bg_Palace.jpg) |
| Electric Jellyfish & Sharks | Explosive Naval Sea Mines | Lunging Abyssal Anglerfish |

### Cast, Treasure & Marine Hazards
| Scuba Diver | The Sea Jinn | Abyssal Leviathan | Sunken Chest |
| :---: | :---: | :---: | :---: |
| <img src="Assets/AbyssOfTheJinn/Art/Sprite_Diver.png" width="160"/> | <img src="Assets/AbyssOfTheJinn/Art/JinnPortrait.jpg" width="120"/> | <img src="Assets/AbyssOfTheJinn/Art/Sprite_SeaMonster.png" width="180"/> | <img src="Assets/AbyssOfTheJinn/Art/Sprite_Chest.png" width="130"/> |

| Electric Jellyfish | Deep-Sea Shark | Explosive Sea Mine | Abyssal Anglerfish |
| :---: | :---: | :---: | :---: |
| <img src="Assets/AbyssOfTheJinn/Art/Sprite_Jellyfish.png" width="90"/> | <img src="Assets/AbyssOfTheJinn/Art/Sprite_Shark.png" width="160"/> | <img src="Assets/AbyssOfTheJinn/Art/Sprite_SeaMine.png" width="110"/> | <img src="Assets/AbyssOfTheJinn/Art/Sprite_Anglerfish.png" width="150"/> |

---

## Features
- **3 Playable Depths** with escalating difficulty, cumulative Gold, and 4 distinct enemy AI behaviors
- **Bilingual UI & Riddles (FR / EN)** with live language switching (`LocalizationService` + `LocalizedText`)
- **Preferences Menu** persisted via `PlayerPrefs` (Music, SFX, Difficulty, Language, Mobile Touch Pad)
- **3 Game Over Conditions** (Empty Oxygen, Caught by Leviathan, Failed Jinn Trial) & **Victory Screen** with Star Rating
- **Responsive UI** (`CanvasScaler` 1920×1080) + 9-sliced rounded glass UI skin (`UISkinFactory`)
- **Procedural Audio & VFX** (`AudioManager` Singleton + `VfxSpawner` particle bursts)
- **Standalone macOS Build** & WebGL/Mobile-compatible controls

## Controls
- **Swim (360°):** `WASD` or **Arrow Keys** *(or enable **Mobile Touch Swim Pad** in Preferences)*
- **Objective:** Refill `O₂` at rising Air Bubbles, collect Gold, dodge hazards, outrun the Leviathan, solve the Sea Jinn's riddles, and swim into the Escape Portal!

## Project Structure
```text
Assets/
├── AbyssOfTheJinn/
│   ├── Art/              # 2D backgrounds, Jinn portrait & transparent PNG sprites
│   ├── Editor/           # AbyssProjectBuilder.cs (Unity Editor scene setup tool)
│   └── Scripts/
│       ├── Core/         # GameSettings, LocalizationService, LocalizedText, AudioManager, SpriteGenerator, UISkinFactory, VfxSpawner
│       ├── Data/         # RiddleData & LevelRiddleBank (9 bilingual riddles)
│       ├── Player/       # DiverController (360° swimming physics) & CameraFollow2D
│       ├── World/        # GoldCoin, OxygenVent, SeaHazard, ChasingMonster, TreasureChest, EscapePortal
│       └── UI/           # GameLevelManager (state machine), MainMenuController, TouchSwimButton, UIPanelSkin, UIButtonJuice
└── Scenes/               # MainMenu, Level1_Shipwreck, Level2_Trench, Level3_Palace
```
