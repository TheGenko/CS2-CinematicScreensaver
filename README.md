# Cinematic Screensaver

[![CI](https://github.com/TheGenko/CS2-CinematicScreensaver/actions/workflows/ci.yml/badge.svg)](https://github.com/TheGenko/CS2-CinematicScreensaver/actions/workflows/ci.yml)

A code mod for **Cities: Skylines II** that turns your city into a screensaver: automatic camera tours with changing
shots, faded through black, while the interface is hidden. Optional visual styles change the look of the image. The
first one is a **miniature** (model railway) look with an automatic tilt-shift blur.

## Features

- **Shot types:** flyover, orbit around a building, follow a vehicle, follow a citizen, and a street drive at road
  level. Each type can be switched on or off and weighted. Shot duration, transition and speeds are adjustable.
- **Miniature style:** a tilt-shift blur with polygonal bokeh, optionally a telephoto lens, clarity, thinner haze and
  lens effects (vignette, bright out-of-focus highlights). One style can be chosen for the screensaver and one for
  the regular game camera, photo mode and cinematic camera.
- **Never changes your game:** the camera, interface, input and rendering overrides are restored when the screensaver
  ends, a save is loaded or the mod is unloaded. The simulation keeps running at its own speed, and the game's speed
  keys still work while the screensaver runs.
- **Exit input of your choice:** Escape always ends the screensaver. Optionally, any key, the mouse or any input ends
  it as well.
- English and German localization.

The mod adds a button to the game's mod menu that opens its panel. Further settings are on the mod's page in the game
options.

## Building from source

### Requirements

- Cities: Skylines II with the official **modding toolchain** installed (game options > Modding). The toolchain sets
  the `CSII_*` environment variables the build relies on.
- .NET SDK (the project targets `net48`, as the toolchain requires).
- Node.js 18 or later for the UI module.
- For the miniature look and release builds: the Unity editor version installed by the toolchain
  (`CSII_UNITYVERSION`), with an activated license.

### Steps

1. Build the shader bundle (needed for the miniature look and for release builds):

   ```powershell
   ./shaders/build-shader-bundle.ps1
   ```

   It writes `shaders/Build/cinematicscreensaver-shaders`, which the C# build embeds into the mod assembly. The
   bundle is a build output and not part of the repository. Without it a debug build still works, but the miniature
   look stays off and the mod log says so. A release build stops with an error.

2. Build the mod. This also builds the UI module and deploys both into the game's local mods folder:

   ```powershell
   dotnet build CinematicScreensaver.sln
   ```

   The toolchain's post-processor targets .NET 6. If only a newer .NET runtime is installed, set
   `$env:DOTNET_ROLL_FORWARD = 'LatestMajor'` before building.

3. Run the unit tests:

   ```powershell
   dotnet test tests/CinematicScreensaver.Tests
   ```

Restart the game to load a new build.

### Project layout

- `src/CinematicScreensaver/`: the C# mod. `Core/` holds game-independent logic (shot planning, the screensaver's
  state machine, the miniature look's parameters). The other folders adapt it to the game (ECS systems, rendering,
  settings, localization, UI bindings). `Mod.cs` is the composition root.
- `ui/`: the UI module (TypeScript/React), loaded by the game's UI.
- `shaders/`: a minimal Unity project that builds the miniature look shader into an asset bundle.
- `tests/CinematicScreensaver.Tests/`: unit tests (xUnit) for the code in `Core/`.

## License

The source code is released under the [MIT License](LICENSE), except for the third-party files and the images listed below.

### Third-party files

The following files come from Colossal Order's official mod templates, shipped with the modding toolchain, unchanged
or adapted. They are not covered by the MIT License of this project.

From the UI mod template (`create-csii-ui-mod`):

- `ui/types/*`
- `ui/tools/css-presence.js`
- `ui/tsconfig.json`
- the base of `ui/webpack.config.js`

From the C# mod template (`csiimod`):

- `src/CinematicScreensaver/Properties/PublishProfiles/*`
- `src/CinematicScreensaver/Properties/PublishConfiguration.xml` (the template's structure, filled in with this
  mod's metadata)

The built UI module bundles React's `react/jsx-runtime` (MIT License, Facebook, Inc. and its affiliates). Its license
notice is shipped next to the module as `CinematicScreensaver.mjs.LICENSE.txt`. The game's own assemblies are
referenced at build time only and are not part of this repository or the mod. NuGet and npm packages used for
building and testing are restored by the package managers and are not part of this repository.

### Images

The thumbnail and screenshots for the mod page (`src/CinematicScreensaver/Properties/Thumbnail.png` and
`src/CinematicScreensaver/Properties/Screenshots/*`) are in-game captures of Cities: Skylines II. The game content
they show belongs to its rights holders. These images are not covered by the MIT License of this project.

## Disclaimer

This is an unofficial fan project. It is not affiliated with, endorsed by or sponsored by Paradox Interactive or
Colossal Order. Cities: Skylines, Cities: Skylines II and Paradox Interactive are trademarks or registered
trademarks of Paradox Interactive AB.
