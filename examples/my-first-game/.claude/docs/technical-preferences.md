# Technical Preferences

<!-- Populated by /setup-engine. Updated as the user makes decisions throughout development. -->
<!-- All agents reference this file for project-specific standards and conventions. -->

## Engine & Language

- **Engine**: Unity 6.3 LTS (6000.3)
- **Language**: C# 9
- **Rendering**: URP (Universal Render Pipeline)
- **Physics**: Unity Physics (built-in)

## Input & Platform

- **Target Platforms**: PC, Console, Mobile
- **Input Methods**: Keyboard/Mouse, Gamepad, Touch
- **Primary Input**: Keyboard/Mouse
- **Gamepad Support**: Full
- **Touch Support**: Partial
- **Platform Notes**: Use New Input System exclusively. No legacy Input Manager.

## Naming Conventions

- **Classes**: PascalCase (e.g., `PlayerController`)
- **Variables**: camelCase for private, PascalCase for public properties
- **Signals/Events**: PascalCase with `On` prefix (e.g., `OnPlayerDied`)
- **Files**: Match class name (e.g., `PlayerController.cs`)
- **Scenes/Prefabs**: PascalCase with category prefix (e.g., `Level_Forest`, `UI_MainMenu`)
- **Constants**: UPPER_SNAKE_CASE

## Performance Budgets

- **Target Framerate**: 60 FPS (PC/Console), 30 FPS (Mobile)
- **Frame Budget**: 16.6ms (PC/Console), 33.3ms (Mobile)
- **Draw Calls**: < 500 (PC), < 200 (Mobile)
- **Memory Ceiling**: 2GB (PC), 1GB (Console), 512MB (Mobile)

## Testing

- **Framework**: Unity Test Framework (NUnit)
- **Minimum Coverage**: 70% for gameplay systems
- **Required Tests**: Balance formulas, gameplay systems, state machines, networking (if applicable)

## Forbidden Patterns

- Legacy Input Manager (`Input.GetKey`, `Input.GetAxis`)
- `GameObject.Find()` at runtime
- Singleton MonoBehaviours without proper lifecycle management
- Coroutines for async operations (use `Awaitable` instead)
- Hardcoded gameplay values (must be in ScriptableObjects or config)

## Allowed Libraries / Addons

- Addressables (asset management)
- Cinemachine (camera)
- DOTween or PrimeTween (animation/tweening)
- TextMeshPro (text rendering)
- Unity UI Toolkit (UI)
- New Input System (input)

## Architecture Decisions Log

- [No ADRs yet — use /architecture-decision to create one]

## Engine Specialists

- **Primary**: unity-specialist
- **Language/Code Specialist**: gameplay-programmer (C#)
- **Shader Specialist**: unity-shader-specialist
- **UI Specialist**: unity-ui-specialist
- **Additional Specialists**: unity-dots-specialist, unity-addressables-specialist
- **Routing Notes**: Route DOTS/ECS work to unity-dots-specialist, asset pipeline to unity-addressables-specialist

### File Extension Routing

| File Extension / Type | Specialist to Spawn |
|-----------------------|---------------------|
| `*.cs` (game code) | gameplay-programmer |
| `*.shader`, `*.hlsl`, `*.cginc` | unity-shader-specialist |
| `*.uxml`, `*.uss` (UI Toolkit) | unity-ui-specialist |
| `*.unity`, `*.prefab` (scenes/prefabs) | unity-specialist |
| `*.asmdef` (assembly definitions) | unity-specialist |
| General architecture review | unity-specialist |
