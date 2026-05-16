# Contributing

Thank you for your interest in contributing to Asset Painter Tool!

## Reporting Bugs

Use the **Bug Report** issue template. Please include:

- Unity version and platform (Windows / macOS / Linux)
- A minimal reproduction case — what mesh setup, what prefabs, what brush settings
- What you expected vs. what happened
- Console errors if any

## Requesting Features

Use the **Feature Request** issue template. Describe the workflow you're trying to achieve, not just the implementation you have in mind — there may be a simpler path.

## Submitting a Pull Request

1. Fork the repo and create a branch from `main`.
2. Test against Unity **2022.3 LTS** at minimum.
3. Keep PRs focused — one feature or fix per PR.
4. Update `CHANGELOG.md` under `[Unreleased]` with a brief entry.
5. Update `README.md` if your change affects installation or usage (brush settings table, limitations, etc.).
6. Open the PR against `main` and fill in the pull request template.

## Development Setup

Add the package to a Unity project via **Package Manager → Add package from disk** and select `package.json`. Unity recompiles on every save.

Editor tests run via **Window → General → Test Runner → Edit Mode**.

## Code Style

- Namespace: `BurntoutStudio.AssetPainter`
- All placement data flows through `PlacementContext` — avoid static state.
- Editor-only types stay in `Editor/`; nothing in `Runtime/` may reference the Editor assembly.
- No comments that restate what the code already says; comments are for non-obvious constraints or workarounds only.
