# Big Dick Logan 1.0.1 setup

The player package has no setup EXEs, batch files, self-extractors, nested archives or network steps. Install.ps1 verifies the manifest and four C# files, then Windows PowerShell 5.1 uses its built-in Add-Type command to compile the visible sources locally. An organization may block unsigned scripts or local compilation.

Uninstall.ps1 uses the same engine in restore mode. The existing 1.0 backup path and receipt format remain valid. The installer verifies data and original files before writing, records a backup and restores previous bytes if a write fails. With a damaged backup or a conflicting edit, it stops for manual recovery.

For scripted use, run Install.ps1 with -GamePath pointing to a supported game directory. Install and Upgrade use the same checked operation. Uninstall and Rollback restore the preceding installation. Tests can supply -Documents to use an isolated directory. Without a game path the scripts show the folder picker.

## Rebuild the player archive

Start with the verified **Data** from the [1.0 archive](https://github.com/gkoogz/XMenOriginsWolverineMaleMod/releases/tag/bde-v1.0), in a folder named Player10. No older setup code runs. Supply the matching original WGame.xxx from your own licensed PC game. From the repository root, use Python 3 and 7-Zip with a fresh output directory.

    python tools\bde\build_package.py .\Player10 'D:\Originals\WGame.xxx' '.\Big Dick Logan'
    & 'C:\Program Files\7-Zip\7z.exe' a -t7z -mx=9 -m0=lzma2:d=128m -ms=on -mmt=2 Big-Dick-Logan-1.0.1.7z 'Big Dick Logan'

The builder pins all 1.0 inputs in manifest-1.0.json. WBX2 stores the original and target lengths, an alignment point and sparse XOR spans of up to 4 KiB. This lets setup reuse the shifted blocks in WGame.xxx. Only the outer 7z archive compresses these spans. Patch.cs reads them and Engine.cs verifies every reconstructed output by hash. All textures and audio are lossless. The builder normalizes source line endings and compares the generated manifest and code hashes. The archive hash can vary with file timestamps and 7-Zip versions.

Verify the extracted files with Setup/Verify.ps1. SHA256SUMS.txt covers all other files in the player folder. Compare the outer archive to the release checksum before running the scripts.

## Runtime

Runtime source `a1322caf28a3f3f398fd5309a0a34369a9d1beb2` and [shared headers at 01503073](https://github.com/gkoogz/MaleModBase/tree/015030738fed5fefdb6e3cfd7190698b7cbe60ce) correspond to the production binary. The optional archive includes these headers under Base/include. For the repository build, clone MaleModBase at the recorded commit and set MALEMOD_BASE_PATH to that clean checkout. Supply the eight matching stock maps from your own game via MALEMOD_STOCK_MAPS as described in tools/costumes/prepare_stock_materials.py. Use build.cmd with MSVC x86 Build Tools, the June 2010 DirectX SDK, PowerShell 7 and Python. The optional source archive also supplies Build-Runtime.cmd for its bundled headers.

The player archive omits the eight stock clothing pixel buffers from Data/d3d9.dll. Stock.cs reads verified blocks from Startup_int.xxx and coalesced.tfc in the player's own installation, fills those buffers and verifies the entire runtime before deployment. Engine.cs applies WBX2 deltas, changes existing checkpoint outfit references, preserves custom settings and verifies backups. The optional movie patch only applies to a matching stock movie.

For regression testing, supply the extracted player package, a directory containing the four stock originals listed under patches in manifest.json, a matching modded game directory, and optionally the previous beta DLL. Tests write only to a temporary sibling folder. No live executable runs.

```powershell
python tools/bde/test_release.py "D:\Test\Big Dick Logan" "D:\Test\Originals" "D:\Games\Wolverine" "D:\Test\Beta2\d3d9.dll"
```

The production binary is preserved byte for byte after local reconstruction. Recompiling from source can produce a different binary. The installer rejects any runtime that differs from the recorded production checksum.
