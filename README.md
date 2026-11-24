# Play Mode Hazard Stripes

A Unity editor package that covers the Editor's windows with translucent yellow and
black hazard stripes while Play Mode is active, so you never mistake Play Mode for
Edit Mode and lose your changes.

![Hazard stripes over an Editor window during Play Mode](Documentation~/screenshot.png)

- The stripes appear when Play Mode starts and disappear when it ends, including on
  windows opened during the session.
- The pattern lines up across windows, so a docked layout reads as one surface.
- Scene and Game views stay clear, so the stripes never get in the way of the game.
- The stripes never intercept mouse or keyboard input.
- Settings are per user and apply to every project.

## Requirements

Unity 6.3 (`6000.3`) or later. Tested on 6000.3.10f1.

## Installation

In the Package Manager window, choose **+ > Install package from git URL...** and enter:

```text
https://github.com/TheJoshuaEvans/unity-playmode-hazard-stripes.git
```

Or add it to your project's `Packages/manifest.json`:

```json
{
  "dependencies": {
    "com.thejoshuaevans.playmode-hazard-stripes": "https://github.com/TheJoshuaEvans/unity-playmode-hazard-stripes.git"
  }
}
```

To pin a release, append its tag to the URL, for example `...stripes.git#v0.1.0`.

## Settings

Open **Edit > Preferences > Play Mode Hazard Stripes** (**Unity > Settings** on macOS).

| Setting         | Default        | Range       | Effect                                                                  |
| --------------- | -------------- | ----------- | ----------------------------------------------------------------------- |
| Enabled         | On             |             | Shows the stripes during Play Mode.                                     |
| Opacity         | 0.05           | 0 to 0.5    | How strongly the stripes show over the Editor.                          |
| Stripe Width    | 23             | 4 to 128    | Thickness of a single stripe in pixels.                                 |
| Angle           | 135            | 0 to 180    | Direction in degrees, counter-clockwise from horizontal. 90 is vertical. |
| Primary Color   | Hazard yellow  |             | Color of the first stripe of each pair.                                 |
| Secondary Color | Black          |             | Color of the second stripe of each pair.                                |

Changes apply immediately, including during Play Mode. **Reset to Defaults** restores
every setting.

Unity's own Play Mode tint still applies on top of the stripes. To use the stripes
alone, set **Preferences > Colors > General > Playmode tint** to white.

The settings are also available from code through `PlayModeHazard.PlayModeHazardSettings`.

## Running the tests

The package's EditMode tests run in any project that lists the package as testable in
its `Packages/manifest.json`:

```json
{
  "testables": ["com.thejoshuaevans.playmode-hazard-stripes"]
}
```

Then run them from **Window > General > Test Runner**. The tests restore your own
settings when they finish.

## License

[MIT](LICENSE.md)
