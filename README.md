# Big Dick Edition 1.0

**X-Men Origins: Wolverine – Uncaged Edition for Windows PC**

Adults only. Includes full male nudity and explicit animations.

[Download the Windows installer ZIP](https://github.com/gkoogz/XMenOriginsWolverineMaleMod/releases/download/bde-v1.0/Big-Dick-Edition-1.0.zip) · [Release notes and checksums](https://github.com/gkoogz/XMenOriginsWolverineMaleMod/releases/tag/bde-v1.0)

Adjust Logan's anatomy, physics, animations and clothing in real time. Choose a tank top or bare chest independently of jeans, open jeans, a jockstrap or no bottoms. Turn on idle chatter for additional voice lines.

## Install

1. Close the game. Extract the entire **Big-Dick-Edition-1.0.zip** to a separate folder.
2. Run **Install.exe**. Select the folder containing **Binaries** and **WGame**. Browse lets you select **Binaries/Wolverine.exe** directly.
3. Click **Install**, then launch normally. Press **F6** when Logan is visible.

Keep the extracted folder. Setup uses your game files to complete the runtime. Copying the Data folder directly will leave the clothing textures incomplete.

| Key | Action |
| --- | --- |
| F6 | Open or close the menu |
| Up / Down | Select a setting |
| Left / Right | Change the value or cycle options |
| Shift + Left / Right | Adjust a slider by five |
| F8 | Reset defaults with the menu open |
| J | Start or stop the ejaculation animation |

Settings save automatically. At the main menu, **View switch** cycles saved camera angles and **Idle video** controls the attract movie.

## Uninstall

Close Wolverine and run **Uninstall.exe** from the extracted folder. Select the same game folder. Keep **WGame/ModBackups/Big Dick Edition** intact. Setup restores the previous files, including an earlier supported beta if you upgraded. It preserves your personal presets and saved games.

## Compatibility

Use a writable, supported Windows PC installation with the original Startup_int.xxx and coalesced.tfc. Setup checks the game packages and refuses conflicting d3d9.dll mods. A modified loading movie is left alone. If d3dx9_43.dll is missing, install [Microsoft's June 2010 DirectX runtime](https://www.microsoft.com/en-us/download/details.aspx?id=8109). Setup requires .NET Framework 4.5 or newer and runs offline. The executables are unsigned.

Extreme settings can clip. The release was checked with clean-install, upgrade and rollback fixtures. Full campaign, animation and level-of-detail coverage remains unverified.

## Development

The [current installer source and manifest](tools/bde) accompany the pinned November production runtime. The optional developer archive contains the matching shared headers. The root Install.ps1, CMD launchers, manifest.json and older release tools document the previous 2.0 beta package. For Big Dick Edition, use the Windows ZIP above.

For runtime builds, see [the build notes](tools/bde/README.md). The game executable, complete game packages, private recordings, personal configurations and development room are excluded from the installer.
