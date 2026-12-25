# Echo

![Echo in motion](preview.gif)

Echo is a little midnight moth for the Windows desktop. Its starry wings and glowing antennae animate locally, even offline. The artwork was generated with OpenAI image generation and the app was developed with Codex.

## Using Echo

Download Echo.exe from [Releases](../../releases) and open it on Windows 10 or 11 with .NET Framework 4.8. Early builds are unsigned and may be blocked by Smart App Control. Keep security protections enabled.

* Move the pointer to lead Echo around the current screen. Pause and Echo wanders near the bottom.
* Click to wave, jump or think. Drag Echo between monitors.
* After 60 seconds without mouse or keyboard activity Echo naps. Input wakes it.
* Right-click Echo or its tray icon to change size, stay in place or exit.

## Privacy

Echo reads the pointer location and the system last-input timestamp. It does not record keystrokes, send data, install a service or register for startup.

## Build

From the project root in Windows PowerShell run

    & "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:winexe /optimize+ /out:Echo.exe /win32icon:Echo.ico /resource:spritesheet-extended.png,Echo.png /reference:System.Drawing.dll /reference:System.Windows.Forms.dll Echo.cs

Run Echo.exe with --test for a hidden smoke test. Zero indicates success.

## Signing status

The first release is unsigned. See the [Code signing policy](SIGNING.md) for the release process and verification instructions. Report issues through GitHub Issues.

## License

The MIT license covers both the code and the artwork.

