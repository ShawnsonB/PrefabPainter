# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Purpose

**AssetPainterTool** is a Unity Editor plugin (UPM package `com.burntoutstudio.assetpainter`) that lets users paint prefabs onto the surface of *any* mesh — not limited to Unity's built-in `Terrain` type. It hooks the Scene View, raycasts against mesh geometry, and places/scatters prefab instances at the hit point with configurable brush settings.

## Package Structure

```
Editor/
  AssetPainterWindow.cs     # EditorWindow + SceneView hook — entry point
  AssetPainterBrush.cs      # Paint() — instantiates prefabs within the brush disc
  BrushSettings.cs          # ScriptableObject holding all brush parameters
  PlacementContext.cs       # Readonly struct passed between window → brush → sampler
  MeshSampler.cs            # Wraps Physics.Raycast; future home of collilder-free intersection
  AssetPainterTool.Editor.asmdef

Runtime/
  AssetPainterTool.asmdef   # Placeholder; no runtime components yet

Tests/Editor/
  AssetPainterTool.Editor.Tests.asmdef
```

## Key Unity APIs in Use

- **`SceneView.duringSceneGui`** — mouse event interception in the Scene View (subscribed in `OnEnable`, unsubscribed in `OnDisable`).
- **`HandleUtility.GUIPointToWorldRay`** — mouse → world ray.
- **`Physics.Raycast`** — primary hit detection (`MeshSampler`). Collider-free fallback (manual triangle intersection) is the next planned extension.
- **`PrefabUtility.InstantiatePrefab`** — preserves prefab links; never use `Object.Instantiate` for placed assets.
- **`Undo.RegisterCreatedObjectUndo`** — every placement must be undoable.
- **`Handles.DrawWireDisc`** — brush gizmo overlay.

## Data Flow

```
SceneView mouse event
  → AssetPainterWindow.OnSceneGUI
      → MeshSampler.Raycast        (world hit)
      → PlacementContext (hit + BrushSettings)
      → AssetPainterBrush.Paint    (instantiate + Undo)
```

## Conventions

- **Namespace:** `BurntoutStudio.AssetPainter` (tests: `BurntoutStudio.AssetPainter.Tests`)
- **`PlacementContext`** is a `readonly struct` — all placement data flows through it; avoid scattered static state.
- **`BrushSettings`** is a `ScriptableObject` so users can save/load presets as assets.
- Editor-only types must stay in `Editor/`; nothing in `Runtime/` may reference the Editor assembly.
- Minimum Unity version: **2022.3 LTS**

## Development Workflow

Add the package to a Unity project via **Package Manager → Add package from disk** and point at `package.json`. Unity recompiles on save; check the Console for errors.

Editor tests run via **Window → General → Test Runner → Edit Mode**.

Single test via CLI (Unity batch mode):

```bash
/path/to/Unity -batchmode -runTests -testPlatform EditMode \
  -projectPath /path/to/TestProject \
  -testFilter "BurntoutStudio.AssetPainter.Tests.<ClassName>.<MethodName>" \
  -logFile -
```

## README Maintenance

**Keep `README.md` up to date whenever features change.** Specifically:

- Adding or removing a brush setting → update the Settings table in README.
- Adding a new interaction (e.g. erase mode, drag-to-paint) → add it to the Usage section.
- Lifting a known limitation (e.g. collider-free mesh support) → remove it from the Limitations section.
- Changing the minimum Unity version → update Requirements.

The README is the public-facing doc for users installing via Package Manager; it should always reflect what the tool actually does.

## Branch

Default branch is `main`.
