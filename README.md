# Starlight Companions

![Echo, Halo, Sol and Vesper](art/companions.gif)

Bring a little midnight moth to your Windows desktop. Echo is the original mascot and the first pet in your library. Pick a built-in companion, add another copy or import your own characters. Each companion can wander, follow the pointer, nap and react to clicks independently.

## Meet the companions

| Pet | Celestial detail |
| --- | --- |
| Echo | The original midnight moth with star-speckled wings |
| Halo | A lavender moon rabbit with a golden crescent pin |
| Sol | A sun axolotl with coral gills and a solar crest |
| Vesper | A two-tailed fox with golden eyes, a red moon and blue foxfire |

All four are built in and work offline. The three additional sprite sheets can be regenerated using Python 3 and Pillow with `python art/render.py`. The library also recognizes previous saved lineups.

## Getting started

Run **StarlightCompanions.exe** on Windows 10 or 11 with .NET Framework 4.8. Check [Releases](https://github.com/StarrLightt01/Echo/releases) for signed builds. The older Echo v0.1.0 is a single-pet preview. Unsigned builds may be blocked by Smart App Control. Keep Windows protections enabled.

1. Right-click Echo and select **Pet library**. Select a name to preview the animation.
2. Choose **Import PNG** to copy a compatible sprite sheet into the library. Its filename becomes the pet name. Duplicate names get a number.
3. **Switch pet** replaces the pet you right-clicked. **Add to desktop** creates a separate companion. Use **Add another copy** from any pet menu to create twins.
4. Drag pets between monitors. Right-click each one to adjust its size, follow the cursor, stay in place or dismiss it. Click to wave, jump or think. After 60 seconds without input, companions nap.
5. Double-click the moth in the notification area to open the library, even when all pets are dismissed. Right-click the tray icon to gather everyone or exit. The app remembers which pets were on the desktop, including duplicates. If the list is empty it starts with Echo. Positions and motion preferences reset.

## Artwork guide

Use a **transparent PNG** up to 20 MiB. Each cell measures 192 by 208 pixels. Place the poses left to right with eight columns. Keep unused cells clear. [Download the Echo example](spritesheet-extended.png) to see the spacing. Echo was generated using OpenAI image generation. Halo, Sol and Vesper are drawn and animated in code. The app was developed with Codex.

| Row (from 0) | Animation | Frames |
| --- | --- | --- |
| 0 | Idle | 6 |
| 1, 2 | Move right, move left | 8 each |
| 3 | Wave | 4 |
| 4 | Jump | 5 |
| 5 | Droop, with frame 4 used for sleep | 8 |
| 6 | Wait | 6 |
| 7 | Work | 6 |
| 8 | Review | 6 |
| 9, 10 | Optional clockwise gaze, from up in 22.5 degree steps | 8 each |

Classic sheets measure 1536 x 1872 and use a neutral face when looking around. Extended sheets measure 1536 x 2288 and include the gaze rows. The importer checks dimensions and samples each required frame for artwork and transparency. It does not assess pose quality. To remove a library entry, exit and delete its copy from the Pets folder below. Built-in artwork stays available.

## Privacy

The app stores imported PNG copies and the desktop list under `%LOCALAPPDATA%\Starlight Companions`. It reads pointer position and the last-input timestamp. It does not record keystrokes, transmit data, install a service or register for startup.

## Build

From this directory in Windows PowerShell run

    & "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:winexe /optimize+ /out:StarlightCompanions.exe /win32icon:Echo.ico /resource:spritesheet-extended.png,Echo.png /resource:art\Vesper.png,Vesper.png /resource:art\Sol.png,Sol.png /resource:art\Halo.png,Halo.png /reference:System.Drawing.dll /reference:System.Windows.Forms.dll Echo.cs

Use --test for the Windows smoke tests. Zero indicates success. See the [Code signing policy](SIGNING.md) for release and verification steps. The repository keeps the original Echo URL.

## License

The MIT license covers the bundled code and artwork. Imported files remain local and retain their own licenses.
