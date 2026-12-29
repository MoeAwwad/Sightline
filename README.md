# Sightline
**A project by MA** · Counter-Strike 1.6 · Windows

Choose a crosshair or import your own PNG. Sightline draws it in a transparent, click-through window centered over the game. It runs locally without a Steam login or API key and leaves your game files unchanged.

**[Download Sightline for Windows](https://github.com/MoeAwwad/Sightline/raw/refs/heads/main/Sightline-Windows.zip)**

Requires Windows with .NET Framework 4.x. This preview build is unsigned. Check your server or tournament rules before using overlays. If Windows blocks the app, leave security protections enabled.

## First game

1. Right-click **Sightline-Windows.zip** and select **Extract All**. Choose a folder you can write to.
2. Open **Sightline.exe**. For a small green dot, choose **Dot**, set **Thickness** to **2 px** and turn off **Outline**. The preview is magnified 3×.
3. Leave **Only show over Counter-Strike 1.6** checked. Minimize Sightline and switch to Counter-Strike 1.6. The overlay appears when the game has focus.
4. Press **Ctrl + Alt + X** once to hide the overlay and again to show it. Try this in a local game first.
5. Click **Exit** after playing. Sightline saves the design in **Sightline.settings** beside the app.

## Customize your aim

| Style | Controls |
| --- | --- |
| Cross + dot | Change arm length, gap and thickness independently. |
| Solid cross | Adjust arm length and thickness. |
| Dot | Thickness controls the width of the square dot. |
| Ring + dot | Arm length and gap together set the radius. |
| Custom PNG | Click **Import PNG**, then adjust **PNG scale** to set the longest side in pixels. |

Use **Color** and **Outline** with any built-in style. **Reset** restores the green cross with a center dot. For a custom design, center the artwork on a transparent canvas up to 2048 × 2048 pixels and 8 MiB. Keep the PNG in place so Sightline can load it next time.

## Troubleshooting

| What you see | What to try |
| --- | --- |
| Ready / Switch to Counter-Strike | This is normal while editing. Switch to the game window titled exactly **Counter-Strike**. |
| No overlay in the game | Click **Show** if hidden. Try windowed mode. Exclusive fullscreen can cover the overlay. |
| Unsure whether the overlay works | Temporarily uncheck **Only show over Counter-Strike 1.6**. Look at the center of your primary display, then check the box again. |
| Two crosshairs | The game still draws its own crosshair. Use the shortcut to identify the Sightline layer. Adjust the original in the game settings. |
| Shortcut is busy | Use the **Show** or **Hide** button in Sightline. |
| Preferences disappeared | Extract the ZIP before running and use a writable folder. The game-only option resets to enabled on launch. |

## Build and test

On Windows with the .NET Framework 4.x C# compiler, run **build.cmd** from the source folder. It compiles **dist/Sightline.exe** and runs the built-in **--test** checks for drawing, spacing and overlay visibility. A zero exit code means those checks passed. In-game placement still needs a manual check.

The preview compiled successfully. Device Guard blocked the local runtime check on the build PC. Compatibility with individual servers and anti-cheat systems is unverified.

[Report a problem](https://github.com/MoeAwwad/Sightline/issues) with your Windows version, display mode and the status shown in Sightline. Keep personal settings and local file paths private.
