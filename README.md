# Abyss of the Jinn (*Les Profondeurs du Djinn*)

A solo 2D underwater adventure & survival riddle game built with **Unity 6.7 LTS (URP 2D)** and **C#**.

## Overview
Descend through **3 underwater depths** (*Sunlit Shipwreck -30m*, *Twilight Trench -180m*, *Sunken Palace of the Jinn -500m*). Manage your **Oxygen (O₂)** tank using air bubble vents, collect cumulative **Gold**, dodge escalating marine hazards (Electric Jellyfish, Patrolling Sharks, Explosive Naval Sea Mines, and Lunging Anglerfish), and outrun the giant **Abyssal Leviathan** chasing you from behind.

Reach each **Sunken Treasure Chest** to awaken the **Sea Jinn** and answer **3 riddles** (at least **2/3 correct**) to banish the monster, unlock the treasure shower, and open the **Escape Portal** to dive deeper.

## Features
- **3 Playable Depths** with escalating difficulty & 4 distinct enemy AI behaviors
- **Bilingual UI & Riddles (FR / EN)** with live language switching
- **Preferences Menu** persisted via `PlayerPrefs` (Music, SFX, Difficulty, Language, Mobile Touch Pad)
- **3 Game Over Conditions** (Empty Oxygen, Caught by Leviathan, Failed Jinn Trial) & **Victory Screen** with Star Rating
- **Responsive UI** (`CanvasScaler` 1920×1080) + 9-sliced rounded UI skin
- **Standalone macOS Build** & WebGL/Mobile-compatible controls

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
