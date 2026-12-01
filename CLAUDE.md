# Auto Battler (Unity)

A small lane-based auto-battler made for a code class. Two towers (Player on the left, CPU on the right) spawn units that walk toward each other and fight on their own.

## Basics
- Unity 6.3 (URP). Main scene: `Assets/Scenes/Game.unity`.
- Scripts: `Assets/Scripts/`. Prefabs: `Assets/Prefabs/`. Data: `Assets/ScriptableObjects/`. Our own art: `Assets/Art/`.
- Kenney asset packs are third-party. Don't edit them.

## How the code is built
- **ScriptableObjects hold the settings, components read them.** Example: `UnitDefinition` (SO) and `Unit` (component), or `ShockwaveDefinition` and `Shockwave`. New features should follow this pattern.
- `Game` is a singleton that holds the two `UnitSpawner`s (the towers). Each spawner knows its `EnemySpawner`.
- `Unit` is a hub that links its parts: `UnitHealth`, `UnitCombat`, `UnitMovement`, `UnitBehaviour`.
- Shockwave: `ShockwaveCaster` on each tower fires a `Shockwave` (a growing transparent sphere) when enemies are in range. It damages, stuns and pushes back enemy units.

## Design principles
- **Data lives in ScriptableObjects.** Every feature, unit or item gets a `...Definition` SO for its tunable values (stats, timings, ranges, prefab). Components read from the definition and never hardcode those numbers.
- **One component, one job.** Split behaviour into small components with a single responsibility (health, movement, combat, casting...). Don't grow one class to do everything.
- **Separate features cleanly.** Each feature has its own scripts, definition asset and prefab. Features talk to each other through small public methods (e.g. `TakeDamage`), not by reaching into another class's fields.
- **Art stays apart from logic.** Models, materials and textures go in `Assets/Art/`. Scripts never depend on a specific look.

## Rules
- **Keep it simple.** This is a teaching project: short, readable code that matches the existing style. Don't add systems that weren't asked for.
- Work on the `Keyhan-Marcos` branch. Run `git fetch` first, because teammates push to it too.
- Make separate commits for art, code and packages. Never push unless asked.
- After every change, give a short report: which files changed, what was added or removed, and how it was tested.
- Don't commit files the Editor or IDE change on their own: `ProjectSettings/ProjectVersion.txt`, `ProjectSettings/ProjectSettings.asset`, `ProjectSettings/URPProjectSettings.asset`, `.vscode/settings.json`.

## Working with the Editor
- The `com.unity.pipeline` package lets the Unity CLI drive the open Editor (`unity status`, `unity command script eval ...`). Use it to build or change scenes, prefabs and assets instead of hand-editing YAML.
- Play mode stays frozen on frame 1 when the Editor is in the background. To check game logic, call the methods directly in Play mode, or ask the user to focus Unity.
