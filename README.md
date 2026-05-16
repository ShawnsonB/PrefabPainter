# Asset Painter Tool

A Unity Editor plugin that lets you paint prefabs onto the surface of **any mesh** — not limited to Unity's built-in Terrain.

## Requirements

- Unity **2022.3 LTS** or newer

## Installation

### From GitHub (recommended)

1. Open your Unity project.
2. Open **Window → Package Manager**.
3. Click the **+** button → **Add package from git URL…**
4. Paste the URL and click **Add**:

```
https://github.com/ShawnsonB/PrefabPainter.git
```

To lock to a specific release, append the tag:

```
https://github.com/ShawnsonB/PrefabPainter.git#v0.1.0
```

### From Disk (local development)

1. Clone the repository.
2. Open **Window → Package Manager**.
3. Click the **+** button → **Add package from disk…**
4. Navigate to the cloned folder and select `package.json`.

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

### Marking Paintable Surfaces

The brush only paints on surfaces that have a **Paintable Target** component. This prevents accidentally painting onto geometry you don't intend to affect.

To mark a mesh as paintable:

1. Select the GameObject in the Hierarchy.
2. Click **Add Component → Asset Painter → Paintable Target**.

Paintable surfaces are outlined in green in the Scene View. The **Is Enabled** checkbox on the component lets you temporarily exclude a surface without removing the component.

> **Note:** The object must also have a **Collider** for hit detection. A warning is shown in the Inspector if no collider is found.

### Painting

1. Open **Tools → Asset Painter** and keep the window focused.
2. Hover over a **Paintable Target** mesh in the Scene View — a green disc shows the brush area.
3. Hovering a mesh *without* a Paintable Target shows a red disc and a "Not paintable" label.
4. **Left-click** to paint prefabs at that location.
5. All placements are fully **undoable** (Ctrl/Cmd+Z).

## Limitations

- Meshes must have a **collider** for hit detection. Support for collider-free meshes (raw triangle intersection) is planned.
- The tool is Editor-only and adds no runtime overhead to builds.

## Contributing

Bug reports and feature requests are welcome — please use the issue templates. See [CONTRIBUTING.md](CONTRIBUTING.md) for pull request guidelines.

## License

[MIT](LICENSE) — © 2026 Burnt Out Studio
