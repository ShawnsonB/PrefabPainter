# Asset Painter Tool

A Unity Editor plugin that lets you paint prefabs onto the surface of **any mesh** — not limited to Unity's built-in Terrain.

## Requirements

- Unity **2022.3 LTS** or newer

## Installation

1. Open your Unity project.
2. Open **Window → Package Manager**.
3. Click the **+** button → **Add package from disk…**
4. Navigate to the cloned `AssetPainterTool/` folder and select `package.json`.

The package will compile and the tool will be available immediately.

## Usage

### Opening the Tool

Go to **Tools → Asset Painter** to open the Asset Painter window.

### Adding Prefabs

Drag one or more prefabs into the **Prefabs** list in the Asset Painter window. The brush will pick from them randomly when painting.

### Brush Settings

| Setting | Description |
|---|---|
| **Radius** | Size of the paint brush disc in world units |
| **Density** | Number of prefabs placed per click |
| **Align to Normal** | Rotates placed prefabs to match the surface normal |
| **Randomize Rotation** | Applies a random Y-axis rotation to each placed prefab |
| **Scale Range** | Min/max uniform scale applied randomly to each instance |

### Painting

1. Select the Asset Painter window so it is active.
2. Hover over any mesh with a collider in the Scene View — a green disc shows the brush area.
3. **Left-click** to paint prefabs at that location.
4. All placements are fully **undoable** (Ctrl/Cmd+Z).

## Limitations

- Meshes must have a **collider** for hit detection. Support for collider-free meshes (raw triangle intersection) is planned.
- The tool is Editor-only and adds no runtime overhead to builds.

## License

MIT
