# Windows setup for Big Dick Edition 1.0

The installer and uninstaller are Windows Forms executables built with the .NET Framework C# compiler. To rebuild them, use a separate working copy of the extracted player ZIP as the package folder. Retain its Data directory and manifest.json.

```powershell
./tools/bde/Build-Setup.ps1 -Package 'C:\Build\Big Dick Edition'
```

Both programs embed the same manifest. Rebuilding changes executable hashes. The published SHA256SUMS applies only to the original release. The Support directory contains optional verification and command-line helpers.

For a scripted install or uninstall use the appropriate executable with `--game "D:\Games\Wolverine"`. Tests can additionally specify `--documents "D:\Fixture\Documents"`. The default is the current Windows account's Documents directory.

## Runtime

Runtime source `a1322caf28a3f3f398fd5309a0a34369a9d1beb2` and [shared headers at 01503073](https://github.com/gkoogz/MaleModBase/tree/015030738fed5fefdb6e3cfd7190698b7cbe60ce) correspond to the production binary. The optional archive includes these headers under Base/include. For the repository build, clone MaleModBase at the recorded commit and set MALEMOD_BASE_PATH to that clean checkout. Supply the eight matching stock maps from your own game via MALEMOD_STOCK_MAPS as described in tools/costumes/prepare_stock_materials.py. Use build.cmd with MSVC x86 Build Tools, the June 2010 DirectX SDK, PowerShell 7 and Python. The optional source archive also supplies Build-Runtime.cmd for its bundled headers.

The player ZIP omits the eight stock clothing pixel buffers from Data/d3d9.dll. Stock.cs reads verified blocks from Startup_int.xxx and coalesced.tfc in the player's own installation, fills those buffers and verifies the entire runtime before deployment. Engine.cs applies WBX1 deltas, changes existing checkpoint outfit references, preserves custom settings and verifies backups. The optional movie patch only applies to a matching stock movie.

For regression testing, supply the extracted player package, a directory containing the four stock originals listed under patches in manifest.json, a matching modded game directory, and optionally the previous beta DLL. Only test folders are written. No live executable runs.

```powershell
python tools/bde/test_release.py "D:\Test\Big Dick Edition" "D:\Test\Originals" "D:\Games\Wolverine" "D:\Test\Beta2\d3d9.dll"
```

The production binary is preserved byte for byte after local reconstruction. Recompiling from source can produce a different binary. The installer rejects any runtime that differs from the recorded production checksum.
