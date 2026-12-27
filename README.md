# Ball Sort

▶️ **[Play the WebGL demo](https://ahsan-rana007.github.io/Ball-sort/)**

A relaxing colour-sorting puzzle game built in Unity. Tap a holder to pick up the top ball and drop it into another holder, sorting every colour into its own holder to complete the level.

## Gameplay / Features

- Classic ball-sort puzzle mechanics with holders, level generation and a level manager
- Level select screen with level tiles, plus a level-complete panel
- Game modes and a tutorial panel for new players
- Main menu, loading and splash screens with animated UI panels
- Sound effects and music with a sound toggle, plus a rating prompt
- AdMob and Unity Ads integration, with a "No Ads" in-app purchase and restore purchases support
- Consent panel for ad personalisation choices

## Tech Stack

- Unity 2021.3.12f1
- C#
- TextMesh Pro, Unity UI (uGUI), Unity Ads, Unity Purchasing
- Google Mobile Ads (AdMob) SDK

## Project Structure

- `Assets/Scripts/` — gameplay, UI panels, level generation and managers
- `Assets/Scenes/` — Splash, LoadingScreen, MainMenu and Main scenes
- `Assets/Prefabs/`, `Assets/Sprites/`, `Assets/Sounds/`, `Assets/Animations/` — game content
- `Assets/GoogleMobileAds/` — AdMob SDK
- `Packages/` and `ProjectSettings/` — Unity package and project configuration

## Getting Started

1. Open the project in Unity 2021.3.12f1 (or a compatible 2021.3 LTS version).
2. Open `Assets/Scenes/Splash.unity`, the first scene in the build settings.
3. Press Play in the editor, or build for Android/iOS from Build Settings.

## Notes

- AdMob and Unity Ads IDs in this repository are placeholders — replace them with your own app and ad-unit IDs before publishing.
- In-app purchase product IDs likewise need to be configured with your own store listings.
