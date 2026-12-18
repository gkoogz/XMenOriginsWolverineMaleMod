# Big Dick Logan 1.0.1

**X-Men Origins: Wolverine – Uncaged Edition for Windows PC**

Adults only. Includes full male nudity and explicit animations.

[Download Big Dick Logan for Windows](https://github.com/gkoogz/XMenOriginsWolverineMaleMod/releases/download/bde-v1.0.1/Big-Dick-Logan-1.0.1.7z) · [Release notes and checksums](https://github.com/gkoogz/XMenOriginsWolverineMaleMod/releases/tag/bde-v1.0.1)

Adjust Logan's anatomy, physics, animations and clothing in real time. Choose a tank top or bare chest independently of jeans, open jeans, a jockstrap or no bottoms. Turn on idle chatter for additional voice lines.

## Install

1. Close Wolverine. Extract the whole **Big-Dick-Logan-1.0.1.7z** to a separate folder with [7-Zip](https://www.7-zip.org/) or a compatible extractor.
2. Right-click **Install.ps1** and choose **Run with PowerShell**. On Windows 11 you may need **Show more options**.
3. Select the game folder containing **Binaries** and **WGame**, then click **Install**. Browse lets you pick **Binaries/Wolverine.exe**.
4. Start the game normally. Press **F6** when Logan is visible.

Keep the extracted folder for uninstall. Setup uses your game to supply the stock clothing textures. Copying Data directly will leave them incomplete.

Already using Big Dick Edition 1.0? The game files are identical. You can keep playing without reinstalling.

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

Close Wolverine. Right-click **Uninstall.ps1** in the extracted folder and choose **Run with PowerShell**. Select the same game folder. Keep **WGame/ModBackups/Big Dick Edition** intact. Setup restores the previous files, including an earlier supported beta if you upgraded. It preserves your personal presets and saved games.

## Compatibility

Use a writable, supported Windows PC installation with the original Startup_int.xxx and coalesced.tfc. Setup checks the game packages and refuses conflicting d3d9.dll mods. A modified loading movie is left alone. If d3dx9_43.dll is missing, install [Microsoft's June 2010 DirectX runtime](https://www.microsoft.com/en-us/download/details.aspx?id=8109). The unsigned scripts run offline with Windows PowerShell 5.1 and .NET Framework 4.5 or newer. They verify and compile the included C# source locally. The only supplied compiled plugin is **d3d9.dll**. If a system policy blocks scripts, leave the policy in place.

Extreme settings can clip. The release was checked with clean-install, upgrade and rollback fixtures. Full campaign, animation and level-of-detail coverage remains unverified.

## Development

The [current installer source and manifest](../tools/bde) accompany the pinned November production runtime. The optional developer archive contains the matching shared headers. The root Install.ps1, CMD launchers, manifest.json and older release tools document the previous 2.0 beta package. For Big Dick Logan, use the player archive above.

For runtime builds, see [the build notes](../tools/bde/README.md). The game executable, complete game packages, private recordings, personal configurations and development room are excluded from the installer.
