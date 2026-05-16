# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

## [0.1.0] - 2026-05-16

### Added
- `PaintableTarget` component to opt any mesh into the paint system
- Asset Painter window (`Tools → Asset Painter`) with brush radius, density, align-to-normal, randomize rotation, and scale range controls
- Drag-and-drop prefab list with per-prefab weights for weighted random placement
- Green brush disc gizmo on paintable surfaces; red disc with label on non-paintable meshes
- Green wire-bounds gizmo on all `PaintableTarget` objects in the Scene View
- Inspector warning when a `PaintableTarget` has no collider
- Brush placement constrained to paintable surfaces — each candidate point is projected back onto a `PaintableTarget` via a secondary raycast, so oversized brushes never place off the mesh edge
- Placed prefabs are parented to the surface object they land on
- Full Undo support for all placements
