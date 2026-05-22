# rogue

`rogue` is a Unity 2D roguelike prototype built around procedural overworld generation, tilemap rendering, turn-style actor movement, ScriptableObject-driven data, and additive scene loading.

## Requirements

- Unity `6000.2.12f1`
- Unity Hub, or a matching Unity Editor install
- Git LFS is not currently required by the repository contents

Unity package dependencies are tracked in `Packages/manifest.json` and `Packages/packages-lock.json`. Key packages include:

- Universal Render Pipeline (`com.unity.render-pipelines.universal`)
- Unity 2D packages, including Tilemap, SpriteShape, Aseprite, PSD Importer, and 2D Animation
- Input System (`com.unity.inputsystem`)
- UI Toolkit / UIElements
- Unity Test Framework

## Getting Started

1. Clone the repository.
2. Open the repository root in Unity Hub.
3. Use Unity `6000.2.12f1` when prompted.
4. Let Unity restore packages and import assets.
5. Open `Assets/Scenes/Infrastructure/Boot.unity`.
6. Press Play.

The build settings include these scenes:

- `Assets/Scenes/Infrastructure/Boot.unity`
- `Assets/Scenes/Infrastructure/Static.unity`
- `Assets/Scenes/Infrastructure/Game.unity`
- `Assets/Scenes/Gameplay/GameWorld.unity`
- `Assets/Scenes/UI/UI.unity`
- `Assets/Scenes/UI/MainMenu.unity`

## Project Layout

```text
Assets/
  _Scripts/
    Audio/          Audio clip assets and playback manager
    Camera/         Camera follow and pan controls
    Core/           Events, input, scene loading, and game time
    Overworld/      World instance, actors, lighting, and world generation
    Scene/          Bootstrap scene loader
    UI/             UI Toolkit controllers, UXML, and USS
  _Data/
    Audio/          Audio clip ScriptableObjects
    Core/Events/    Game event assets
    _Overworld/     Actor, world-gen, terrain, feature, and visual data
    UI/             UI screen and overlay data
  Art/
    Audio/          Music, UI sounds, and other audio files
    Tiles/          Imported tile assets
    Rule Tiles/     Tilemap rule tiles
    UI/             UI sprites
  Prefabs/          Runtime prefabs for map generation, actors, POIs, and lighting
  Scenes/           Infrastructure, gameplay, and UI scenes
  Settings/         URP, input actions, and scene templates
```

## Main Systems

### Scene Flow

`Bootstrap` loads configured scenes additively from the boot scene. Runtime scene changes are routed through `SceneSwitcher`, `SceneLoader`, `EventBus<SceneSwitchEvent>`, `EventBus<UnloadSceneEvent>`, and `RequestBus<SceneSwitchEvent, bool>`.

The main menu lives in `Assets/Scenes/UI/MainMenu.unity`. `MainMenuController` starts menu music, handles Play/Options/Quit buttons, and switches into `GameWorld`.

### World Generation

World generation is configured with ScriptableObjects in:

- `Assets/_Data/_Overworld/WorldGen/Config/World Gen Config.asset`
- `Assets/_Data/_Overworld/WorldGen/Config/Terrain Rule Set.asset`
- `Assets/_Data/_Overworld/WorldGen/Features/Feature Config.asset`
- `Assets/_Data/_Overworld/WorldGen/Visuals/Terrain Palette.asset`

`WorldMapGenerator` builds the overworld in two main stages:

1. Landmass generation from height noise, sea level, continent falloff, and smoothing.
2. Climate and terrain assignment from temperature, moisture, altitude, water proximity, and terrain rules.

`FeatureMapGenerator` adds POIs, rocks, vegetation, placement masks, terrain eligibility, spacing, and water-distance constraints.

`WorldInstance` creates the map at runtime, publishes generated world data, renders terrain through `WorldMapRenderer`, and renders features through `FeatureMapRenderer`.

### Actors and Input

Input is handled through `Assets/Settings/InputSystem_Actions.inputactions` and `InputManager`.

Current input events include:

- Player movement via `MoveInputEvent`
- Escape/action events via `ActionPerformedEvent`
- Middle-click camera dragging via `MiddleClickDragEvent`

`OverworldPlayerController` subscribes to movement events and moves the assigned `OverworldActor`.

### Time and Lighting

`GameTimeController` tracks turns, in-world clock time, calendar values, and time-of-day stages. It raises snapshot and stage-change events through ScriptableObject game events.

`OverworldLightingGrid` builds a tilemap overlay from generated world data and updates darkness based on registered `OverworldLightSource` instances and time-of-day stage changes.

### Events

The project uses two event patterns:

- Generic static events through `EventBus<TEvent>` and `RequestBus<TRequest, TResult>`
- ScriptableObject game event assets under `Assets/_Data/Core/Events`

Use the ScriptableObject event assets when designers need scene/object wiring in the Inspector. Use the generic bus for code-level runtime events.

## Development Notes

- Keep Unity `.meta` files committed.
- Do not commit generated Unity folders such as `Library/`, `Temp/`, `Logs/`, `Build/`, or `UserSettings/`.
- Regenerated IDE files (`*.csproj`, `*.sln`) are ignored by `.gitignore`.
- ScriptableObject game data lives under `Assets/_Data`; prefer extending existing data assets over hardcoding configuration into MonoBehaviours.
- The repository currently does not contain an obvious test suite under `Assets`, although the Unity Test Framework package is installed.

## Useful Entry Points

- `Assets/_Scripts/Scene/Bootstrap.cs`
- `Assets/_Scripts/Core/Scene/SceneSwitcher.cs`
- `Assets/_Scripts/Core/Input/InputManager.cs`
- `Assets/_Scripts/Core/Time/GameTimeController.cs`
- `Assets/_Scripts/Overworld/WorldInstance.cs`
- `Assets/_Scripts/Overworld/WorldGen/Core/WorldMapGenerator.cs`
- `Assets/_Scripts/Overworld/WorldGen/Features/FeatureMapGenerator.cs`
- `Assets/_Scripts/Overworld/WorldGen/Vizualization/WorldMapRenderer.cs`
- `Assets/_Scripts/Overworld/Actors/OverworldPlayerController.cs`
- `Assets/_Scripts/Overworld/Lighting/OverworldLightingGrid.cs`

