# Workflows

## release.yml — Build and Release

Builds C# bindings and publishes a GitHub Release with NuGet package.

- **Trigger**: automatically via `repository_dispatch` from `rgb-lib`, or manually
- **Input**: `rgb_lib_version` (e.g. `v0.3.0-beta.15`)
- **What it does**:
  1. Downloads the native C-FFI library from `rgb-lib` release for each platform
  2. Builds the .NET project per platform (Linux x64, macOS ARM64, Windows x64)
  3. Combines all native libraries into a single multi-platform NuGet package
  4. Creates a GitHub Release with the tag and `.nupkg`

## test.yml — Test Library (local)

Tests the C# bindings using **local** (checked out) code.

- **Trigger**: push to `main`, PRs to `main`, after release workflow, or manually
- **What it does**:
  1. Downloads native C-FFI library from latest `rgb-lib` release
  2. Builds the .NET project
  3. Runs `tests/RgbLib.Tests` against the local project reference
  4. Tests on Ubuntu, macOS, and Windows

## test_tag.yml — Test Library (published tag)

Tests the **published** NuGet package — simulates what end users do.

- **Trigger**: push of a `v*` tag (i.e. right after a release)
- **What it does**:
  1. Downloads native C-FFI library from latest `rgb-lib` release
  2. Replaces local project reference with the published NuGet package version
  3. Runs `tests/RgbLib.Tests` against the published package
  4. Tests on Ubuntu, macOS, and Windows