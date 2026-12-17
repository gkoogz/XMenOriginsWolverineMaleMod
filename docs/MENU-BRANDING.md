# Main menu branding

The game adapter replaces the native title and old blood art on the main-menu
backbuffer with two loose transparent PNGs. Both must load before the native
draws are suppressed. Missing assets leave the original menu artwork visible.
Neither PNG belongs in Git.

Install beside `Binaries/d3d9.dll` as:

- `Binaries/MenuBranding/title-and-blood.png`: SHA-256
  `a8fa02bcbc269bc527b6e4147c94d3b0bab5bab35ab55ee5ebdce4993b7d0360`.
  Derived from the game's original title and blood splat.
- `Binaries/MenuBranding/edition-stamp.png`: SHA-256
  `bed0c75dbfcbb41ca4e6c7dbfc52538adfecb7e59b6f177520f9c676f1a149af`.
  The user's replacement transparent red stamp supplied October 9, 2026.

Coordinates on a 1280 × 720 canvas:

| Layer | X | Y | Width | Height | Rotation |
| --- | ---: | ---: | ---: | ---: | ---: |
| title and blood | 284.906942 | 78.109306 | 1280 | 370 | 0° |
| stamp | 742.523903 | 299.109968 | 438.413064 | 146.14 | -4° |

The runtime stamp pulses over 2.2 seconds about its center: size 100–102% and opacity
88–100%. That overlay appears on the title and main menu. Its asset is RGBA and
the black shown in some image viewers is transparent.

## Full-screen loading movie, October 24, 2026

The same stamp is baked into `WGame/Movies/loading_screen_final.bik` at
1280x720 canvas coordinates X458, Y392, width438, height146, rotation-4 degrees.
This translates the menu placement with the logo's displacement, keeping the
stamp below and toward the right side of WOLVERINE. The loading stamp is static;
the original 30-frame, 30fps, one-second background loop and no-audio layout remain.
`DefaultGame.ini` already selects this filename. Other language variants remain
stock. No runtime DLL or menu artwork is changed by this asset update.

Stock movie SHA-256: `d5bfb1f25794d2dc94b80accbd717d1c7261d87355b65e143d94c9f7e126d8dc`.
Installed movie SHA-256: `115f056a7979dc86ceda22fff0f30cf72402647e053ce522b1592a6a863b4f3d`.

Reproduce with `tools/branding/build_loading_branding.py`, supplying the private
stock movie, installed stamp, FFmpeg, official RAD Video Tools `radvideo64.exe`,
and a separate output directory. It validates the input hashes and uses Binkc's
Bink1 encoder; do not use Bink2 or replace the game's decoder. The recipe and
native verifier are source-only. Licensed pixels and tool executables stay private.

The staged and installed movie were decoded through the game's original x86
`binkw32.dll` using `tools/branding/verify_bink.cpp`. All30 frames were processed;
the first native-decoded frame was visually reviewed. FFmpeg also decoded the
whole file. Actual in-game loading playback has not been observed. The existing
anatomy runtime remains byte-identical, so no new attachment certification is
claimed from this video-only change.

Private work and rollback: `D:/MaleMod/Work/wolverine/loading-branding`.
`tools/branding/install_loading_branding.ps1` preserves the exact stock movie and
attributes, atomically replaces only the expected stock file, and writes
`rollback/install.json`. Restore with `tools/branding/restore_loading_branding.ps1
-Receipt D:/MaleMod/Work/wolverine/loading-branding/rollback/install.json`;
`-ValidateOnly` checks the backup and current movie without restoring it.
This is a local asset update, not a published release or a change to beta2's manifest.

Observed in the isolated native game copy at 1280 × 720 on October 9, 2026:
the replacement title, blood, and requested stamp display on the title screen
and main menu, while the menu choices remain usable and gameplay does not show
the overlay. An attachment regression matrix and sampled side/oblique grey-room
captures were made for this runtime source. The full attachment gate remains
incomplete because every state, LOD, view, motion case, and campaign transition
has not been visually accepted. Keep the accepted runtime and exact rollback.
