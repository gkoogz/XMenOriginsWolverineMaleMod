## December 17, 2026 — Big Dick Logan 1.0.1

Packaging release bde-v1.0.1 supersedes bde-v1.0. The public title changed
to Big Dick Logan. The old backup path WGame/ModBackups/Big Dick Edition
and 1.0 receipt format remain compatible. Windows PowerShell 5.1 loads
verified C# source with Add-Type. Install.ps1 and Uninstall.ps1 replace
the two EXEs. The player archive includes only the required compiled
game plugin, visible as Data/d3d9.dll. Setup fills the eight omitted
texture buffers from the local game and verifies the complete file.
WBX2 sparse XOR patches include an alignment point for WGame.xxx.
See tools/bde/README.md for the reproducible player folder and pinned inputs.

The 7z file is 69,038,534 bytes. SHA-256
f1f9eadbac613fbcf71993a3c112602eaec1defce01ffa3f490e0c9d7489007f.
The game runtime source remains a1322caf28a3f3f398fd5309a0a34369a9d1beb2
with Base 015030738fed5fefdb6e3cfd7190698b7cbe60ce.
The production and installed Binaries/d3d9.dll both match
88d1db4c5cd04910ba1c7c515570c33ca135604537872e8b917513f101e66953.
A fresh MSVC compile succeeded with a different hash. The player archive
uses the production runtime. The live installation and settings were untouched.

The extracted download passed clean install, beta 2 upgrade, reinstall,
duplicate and conflict rejection, modified code/data rejection, damaged
backup protection and exact rollback on isolated fixtures. Uninstall.ps1
also restored an installation made with the original 1.0 setup sources.
Offline tests passed for resting contact, root transition, 1,024 collar
cases, 2,000 motion states, 400 force-only states, 51 poses and settling.
No new native run. Full visual attachment, animation, both body resources,
LOD and campaign coverage remain unverified. Keep the previous rollback.
Nexus moderation of 1.0 is separate from GitHub release status.

## December 17, 2026 — Big Dick Edition 1.0

The player release is tagged bde-v1.0. Its manifest and setup sources are in
tools/bde. Root installer scripts and manifest.json remain legacy beta inputs.
The game runtime source is a1322caf28a3f3f398fd5309a0a34369a9d1beb2.
Shared Base 015030738fed5fefdb6e3cfd7190698b7cbe60ce is on release/wolverine-bde-1.0.
The selected production d3d9.dll in Binaries matches the November 3 receipt
and production build. The installed runtime SHA-256 is
88d1db4c5cd04910ba1c7c515570c33ca135604537872e8b917513f101e66953.
No live installation or replacement was performed. Installer backups live in
WGame/ModBackups/Big Dick Edition under the selected game root.
The archive SHA-256 is ad6a7f522bd01cac90347770c72030d10d025bc507edd0a121a4e264fdca6f96.

The matching runtime sources recompiled successfully. The fresh DLL differed
from the original production DLL. Setup reconstructs the original during
installation using clothing maps from the local game. All three cooked game
packages, the menu overlay assets, the stamped loading movie, skin maps,
22 public idle clips and runtime matched the verified release targets.
Public defaults replace personal data in the distribution. No TeachingAudio
recordings, game executables, full cooked packages or private captures ship.

Offline tests passed for resting contact, root transition, 1,024 collar cases,
2,000 motion states, 400 force-only states, 51 numerical pose cases and settling.
Installed and uninstalled the extracted archive on clean and beta 2 fixtures.
Original bytes and read-only settings restored. Duplicate installs, third-party
proxies, incompatible game files, changed outputs and bad backups were rejected.
Reinstall passed. No new native or visual run. Full attachment, animation, LOD
and campaign coverage remains incomplete. Prior observations and limitations
are recorded below.

## November 3, 2026 — resting contact installed

The approved Studio flaccid contact correction is installed in the normal game.
Only the contact envelope changes: at shaft state 2 it uses the measured barrel
radius instead of the former 1.2–1.4 padding. The original expressions remain
on states 0 and 1 to preserve their floating-point behavior. Root placement,
compliance, glans sculpt, UVs and user tuning are unchanged.

Production DLL SHA-256: `88d1db4c5cd04910ba1c7c515570c33ca135604537872e8b917513f101e66953`.
The isolated source ref is `a1322caf28a3f3f398fd5309a0a34369a9d1beb2`; shared Base
pin is `015030738fed5fefdb6e3cfd7190698b7cbe60ce`. These are local refs, not a
published release. The production DLL has no private factory/input hooks.

Evidence and guarded rollback are under `D:/MaleMod/Work/base/resting-contact`.
The 21-case offline comparison is finite; all 14 firm/intermediate cases are
byte-identical to the approved crown build. The matching isolated native build
rendered 21 angle captures and the 20-case control/garment matrix, then the
opening airborne campaign. Exact children closed and audio was restored.
The campaign wrapper had a close-time race after capture: its original DLL was
restored separately. Its disposable test preset remains; byte-exact restoration
of that test-only INI is not claimed. Retail settings were not used by the test.

`rollback-wolverine/install.json` records the installed hash and the preserved
WolverineLive, camera-preset and TeachingFluid hashes. `Restore-Wolverine.ps1`
restores only the previous DLL with identity checks. Exhaustive campaign
animations/resources/LODs and fine surface inspection in muted room lighting
are not claimed. The existing combined-maximum crown pinch is outside this fix.

## November 2, 2026 — crown sweep installed

The normal Wolverine installation uses the approved model. The production
runtime at `C:/Games/X-Men Origins Wolverine/Binaries/d3d9.dll` has SHA-256
`4c93d4904cfb1992d6e1d8c61be9220568f656ea694cdd5794a4e7dc1fb13247`.
The source snapshot is `8164fbf1bc52cea804fd3679c9ab833205e2f398` and the
Base asset pin is `7a6679596ccec866c109e8aaa3715fb77c7138b6`. The production
build and isolated native test build use the same geometry. Only the production
DLL was deployed. Fifteen offline control cases passed. The isolated game
rendered 21 grey-room views and entered the opening campaign with the authored
surface. The native test DLL includes the sealed capture hooks.

The original runtime and its SHA-256, destination, protected settings and
capture receipts are under `D:/MaleMod/Work/base/crown-sweep/rollback-wolverine`.
The previous retail SHA-256 is
`25ca1204061a0a7c0bcdc7943031d8ac8263a1d12c9b4c588efb64d3339ba3fa`.

## October 24 - loading-screen edition stamp installed

User requested the existing BIG DICK EDITION menu stamp on the full-screen
loading screen, in a similar position relative to the title logo. Added a
source-only FFmpeg/RAD Bink1 recipe plus guarded asset install/restore and an
x86 verifier under tools/branding. Installed only
C:/Games/X-Men Origins Wolverine/WGame/Movies/loading_screen_final.bik.
Movie SHA256:115f056a7979dc86ceda22fff0f30cf72402647e053ce522b1592a6a863b4f3d.
Placement458,392/438x146/-4degrees on1280x720. The original loop's30frames,
30fps/1second and no-audio layout remain. Original and rollback receipt:
D:/MaleMod/Work/wolverine/loading-branding/rollback/install.json.
Rollback ValidateOnly passed. The staged and installed file decoded through
the original game binkw32.dll; all30frames processed and first frame reviewed.
FFmpeg full decode also passed. In-game loading playback remains unobserved.

Installed d3d9.dll remains25ca1204061a0a7c0bcdc7943031d8ac8263a1d12c9b4c588efb64d3339ba3fa;
both menu PNGs retain their documented hashes. No anatomy, garment, Base,
settings, saves, audio or locale variants changed. Full attachment gate was
not rerun or claimed for this video-only edit. No runtime rebuild, game launch,
release, commit or push. Source branch codex/storage-consolidation-20261020
matches its upstream before these working edits and is4commits ahead of origin/main.
See docs/MENU-BRANDING.md for exact assets, recipe and limitations.

## October 20 - storage consolidation

Canonical repositories now live under D:/MaleMod; all generated/private working data belongs in D:/MaleMod/Work. Read docs/STORAGE-LAYOUT.md before generating output. Current source is backed up on GitHub branch codex/storage-consolidation-20261020. Historical backup images, preview games and diagnostic banks were explicitly retired by the user; old evidence paths below are historical, not retained files. No new runtime was installed by this storage operation.

## October 10 - user accepted the sewn-boundary correction

The user confirmed the installed correction is liked and requested a GitHub
push. This checkpoint commits the exact installed runtime source overlays and
Base pin 47023a7, together with the build and focused verification tools.
The Base pin is published on codex/pouch-cage. The runtime SHA and evidence
scope below remain unchanged. This is a source push, not a new release package.
Unrelated experimental working changes remain outside this checkpoint.

## October 10 - sewn boundary and saddle correction installed

Installed production 25ca1204061a0a7c0bcdc7943031d8ac8263a1d12c9b4c588efb64d3339ba3fa
to C:/Games/X-Men Origins Wolverine/Binaries/d3d9.dll; hash verified.
Base pin 47023a7f53d794cff84f2f423ba6a7d1fb98ec0f. Source identity
10ea90218b16ac10c5d7ac93fc272fa2bd327b5746172a2aac6064302192c1d7.
Only shared pouch_cage.hpp changed among 566 compiled inputs.
The fitter now derives the cage boundary from the actual sewn polygon and
propagates exact seam detail, replacing the former immediate elliptical base.
Removed the upper local-radius release responsible for the saddle depression.

Focused source regression passes and fails against the previous oval-base code.
Reviewed 20 native control cases, 22 orbit/size views, three exposed attachment
views, 13 selected motion frames and four campaign captures. No fitting rejects.
Representative room preparation means remained around 2.9-3.1 ms. No new paired
FPS benchmark is claimed. Room run 20261010-150456-a7043c and campaign run
20261010-151021-5a10b3 closed; room prior DLL restored; no host input/focus used.
This is the requested focused development update. Full attachment certification
is false: exhaustive all-LOD/body-resource/motion combinations were not rerun;
prior source-identical body evidence is retained separately. No continuous
collision or campaign reload-cycle claim. Private receipt:
D:/MaleModBuilds/jockstrap-boundary-20261010/install-evidence.json.

Exact rollback to the rejected 6fb31e30 build is retained at
C:/Games/X-Men Origins Wolverine/WGame/ModBackups/
Meridian-development-20261010-151424-022be3/Restore.ps1; the earlier accepted
9919da09 rollback chain remains intact. Installer verified protected files and
rollback. Saves/settings/audio preserved. No push or release; canonical main
remains 68 commits ahead of origin with pre-existing and current working edits.
User acceptance of the replacement appearance remains separate from this review.

## October 10 - oval attachment and saddle correction in progress

The user rejected installed 6fb31e30: its oval shoulder remained and the upper
local-radius release introduced a saddle. Previous visual acceptance below is
superseded for garment shape. The authored seam is already the actual waistband
arc plus side hems. FitPouchCage replaced its adjacent rows with an ellipse.
New Base pin 47023a7f53d794cff84f2f423ba6a7d1fb98ec0f instead seeds each cage ray
from its intersection with the sewn polygon, preserves nonplanar seam detail
continuously, pins cage row zero, and removes the upper local-radius release.
A nonelliptical outline regression fails the old code and passes the correction.
Source identity 10ea90218b16ac10c5d7ac93fc272fa2bd327b5746172a2aac6064302192c1d7:
565/566 compiled inputs unchanged; only shared pouch_cage.hpp differs.
Native review and installation remain pending. Private build/evidence directory:
D:/MaleModBuilds/jockstrap-boundary-20261010. No complete attachment gate claim.

## October 10 - waistband cone correction installed

Installed 6fb31e30af86dd88ec8b32f3d5b7ab0e341a1c48d6477238f5415fc09b6fb4de
to C:/Games/X-Men Origins Wolverine/Binaries/d3d9.dll. Base pin
add4d255ce9faae485c1f9502e296e132c681b10; source identity
870e94086e24554186e9d606052d71ad9c36c8ca233aa692b912c848537a9bca.
Exactly one compiled input changed: shared garments/pouch_cage.hpp.
Upper-waist rays blend local contact into the original distal envelope,
allowing a curved waistband transition while retaining the rounded underside.
Removing the whole envelope made the pouch lumpy and was rejected.
565 anatomy/physics/material/control/binding inputs remain byte-identical.

Focused acceptance: shared seam/covariance/finite/cadence test, source provenance,
20 native control cases, 22 views, 3 exposed attachment views and reviewed motion
samples; original campaign front/side running with tank and pouch. No fitting
rejections; representative preparation remains around 2.8-3.0 ms. Prior broad
unchanged-body numerical/LOD evidence retained by source identity, not rerun
exhaustively. No continuous collision or fresh reload-cycle claim.
Room run 20261010-143041-fa3d43 and campaign 20261010-143835-02b23a closed.
Room prior DLL restored. No host input/focus. Private evidence:
D:/MaleModBuilds/jockstrap-waist-20261010/install-evidence.json.

Exact rollback: C:/Games/X-Men Origins Wolverine/WGame/ModBackups/
Meridian-development-20261010-144251-69d5b0/Restore.ps1. Prior runtime9919da09
retained; installer verified rollback and protected saves/settings/audio.
Canonical c718b1b plus named overlays; Base compatibility pins local. No push
or release. Existing uncommitted work retained. Other spokes adopt the shared
pin with their own binding/visual checks.

## October 10 - optimized pre-shaped jockstrap installed

Installed normal runtime 9919da09202c9e339db79a4b38df95eeaa0118055dc121df3759279f8c829cb8
to C:/Games/X-Men Origins Wolverine/Binaries/d3d9.dll. Canonical c718b1b plus
named hashed overlays, Base pin 3ee59844520e9e4ca6ad949594df9e6c9b2a297c;
source identity 37e6b6afca3d61f4b49105fa0197e8bd4bba4f93731821abbaebb327b28672dd.
Exact rollback: C:/Games/X-Men Origins Wolverine/WGame/ModBackups/
Meridian-development-20261010-134102-530873/Restore.ps1 (prior ab1f8d8e).
Installer, installed hash, protected save/settings/audio hashes and rollback
ValidateOnly passed. No private test hooks in installed DLL.

Pre-shaped cage/local contact, CPU source caching and covered cadence replace
the expensive walker; covered support damping, coherent minimum Length and
measured Angle bounds repair visual failures; buffer ownership resets on reload.
147 static / 540 motion / 480 pulse numerical cases passed. Actual character
has one supported LOD and both body resources were covered. Required sampled
attachment gate recorded: 133 room images plus campaign evidence, all 3 states,
size combinations, extreme mapped angles, orbit and motion. This is sampled
visual acceptance, not continuous collision or every possible pose proof.

Paired fitting CPU 37.875 -> 2.110 ms (94.43% less, 18x). Final native campaign
Tank + Jockstrap averaged 32.124 ms / 31.13 FPS over 1,080 active frames at720p.
Landing, damage, running, death and checkpoint rebind/visibility observed.
Post-reload movement was not captured before bounded timeout. Room exit0,
campaign bounded exit124; no owned game remains. Room prior DLL restored.
The earlier host MEMORY_MANAGEMENT BSOD also occurred October8; cause remains
unknown and no machine stability fix is claimed. Short reruns completed.

See canonical docs/JOCKSTRAP-PLAYABLE-ACCEPTANCE.md and private evidence
D:/MaleModBuilds/jockstrap-acceptance-20261010/install-evidence-final.json.
No commit/push/release. Named overlays and unrelated dirty work retained;
Wolverine ahead68. Other spokes adopt pinned shared Base with native tests.

## October 10 - pre-shaped pouch implemented; native room measured, full gate pending

Shared Base pouch cage/budget pin c2bf9699646a607e48f272d88eb4d58bc6b2f49d
replaces the walking/following/retry path in current Wolverine source. Local
24x17 controls, outward seam winding, rounded interpolation and local sampled
contact preserve the sewn boundary. Persistent CPU authored geometry avoids
repeated GPU readback; exact-input support caching and 120 Hz covered contents
plus alternate-frame fine skin reduce the other dominant costs.

Paired 14-pose replay: optimized walker 37.875 -> cage 2.110 ms, 94.43% less fit
CPU. Final sealed native run 20261010-114753-6238ec: 22 views, 49 motion samples,
20 control cases, no fit rejection; settled 25.209 ms / 39.7 FPS over 2,040
frames at 1280x960. This is private-room cadence, not retail campaign parity.
72 complete geometry frames remain byte-identical after the CPU buffer change.
Original material restored after an unlit probe showed later native attenuation;
no speculative shadow bypass remains. See Base docs/JOCKSTRAP-CAGE-IMPLEMENTATION.md
and D:/MaleModBuilds/jockstrap-cage-20261010/report/Pouch-comparison.html
(103 original embedded images, source/hash checks and JavaScript syntax pass;
browser preview not verified because local URL policy blocked it).

Normal uninstalled DLL: D:/MaleModBuilds/jockstrap-cage-20261010/production-original-lighting/d3d9.dll
SHA256 2c45bbf6e84f042bb7939b99fa477d6a0d965896ac994260f2d0466832a4b61d.
Test-only candidate16 SHA256 1e1e020778b47d115cb2c28d2a6f167edeac5d4dd376cde13c01aa64b2ad8c45.
Normal build uses canonical c718b1b plus named overlays and pinned Base; sealed
native harness inherits 3fe6ddc/Base608f with named current overlays, separately
recorded. Full attachment/LOD/campaign/human-feel acceptance remains FALSE;
contact audit is sampled and excludes the first two sewn display rows. Retail
ab1f8d8e is unchanged. Final owned child exited 0; room DLL restored to74ec982f,
no diagnostic request files remain, no host input/focus. No push or release.
Shared tests/provenance and normal build pass. Full Base verify still fails at
preexisting motion-header extraction drift; sandbox recipe still reports the
preexisting sealed_d3d9.hpp hash mismatch. Do not refresh unrelated hashes.
Compatibility pin is local/unpushed; main working changes remain uncommitted.

## October 10 - completed jockstrap optimization and rejected oval comparison

See Base docs/JOCKSTRAP-OPTIMIZATION-COMPARISON.md and the self-contained report
D:/MaleModBuilds/jockstrap-audit-fixes-20261010/report/Jockstrap-comparison.html.
Final paired replay: 139.876 -> 36.044 ms (74.23% less rebuild CPU), identical
geometry/rejection receipts. Local Base pin bd7c4a77387b3f340c1ee2b3aa4a63300519d922
plus Wolverine attempt guard and all-call timing are implemented. The separate
16-section loft takes 1.068 ms but is VISUALLY REJECTED: side views show ribs,
protruding lobes and excessive maximum-size volume. Do not adopt it.
Production candidate DLL SHA256 9d23137b8cc279be1152942cc05a31491d6f4854c963762222d4233ff4432262
is built privately, not installed. Retail remains ab1f8d8e. Relevant tests and
replay pass; full Base verification still hits prior CMake motion-provenance
drift. Partial native room comparison is not full attachment/LOD/campaign
acceptance. Both owned runs closed; no host input/focus. No push or release.
Compatibility pin is local/unpushed; unrelated working changes are preserved.

﻿## October 10 - donor and GPU fabric fallbacks rejected

An older donor-driven 80x24 native prototype was fast (1.536 ms Update, .812 ms Draw), but its saved moving-room captures show a hanging flap and exposed center. A corrected private direct-fabric experiment remained a small grey thigh-side patch at about 2.86 ms sampled title Draw. A separate private GPU fabric split reused the game's already posed anatomy buffer, drawing 31,998 covered triangles as cotton and 3,002 as skin. Native front capture in run 20261010-000707-9d5a22 shows a dangling white anatomy-shaped strip without a pouch or waist support. These are rejected visual candidates. Their code and DLLs stay only in D:/MaleModBuilds/jockstrap-cadence-20261009 and D:/MaleModBuilds/jockstrap-cadence-20261010.

No production algorithm or retail file changed. The retail DLL remains SHA-256 ab1f8d8e028a1239474465aa5f98faedea45860e1547aff21ad4db8d4087a1a7, its exact rollback remains intact, and the owned game child was closed. The jockstrap replacement still needs a pose-stable measured sewn edge and fitted front pouch before adoption or installation. See Base docs/HANDOFF.md for the complete trial sequence and evidence boundaries.

## October 10 - fast garment compromises fail native visual gate

The user authorized reasonable performance and visual compromises. Private 32x24 room trials measured title Draw means of 1.46 ms for unguarded reuse, 2.33 ms for a cached follower, 4.35 ms for the earlier uncertified fallback, 5.39 ms for an adaptive radial shell, and 64.87 ms for local contact repair. None is deployable: native movement showed a side flap, vanishing pouch, anatomy masking gaps, a flat front panel, or another seam-order failure. A direct fabric pass over the current skinned anatomy reached 2.87 ms sampled title Draw, but a native gameplay front capture showed a grey patch on a thigh instead of a pouch; the semantic region mask reproduces the existing covered/retained triangle split. It was rejected. Captured static poses were insufficient to predict those moving failures. Exact run folders and the shared design conclusion are in Base docs/HANDOFF.md.

The runtime source, Base pin and retail installation have not changed in this follow-up. Retail SHA-256 remains ab1f8d8e028a1239474465aa5f98faedea45860e1547aff21ad4db8d4087a1a7. The prior rollback is still C:/Games/X-Men Origins Wolverine/WGame/ModBackups/Meridian-development-20261009-194250-919fc7/Restore-MenuBranding.ps1. Keep the jockstrap replacement uninstalled. Redesign the measured sewn boundary and pouch bindings across body and anatomy, then adopt a shared Base surface/contact method through a new pin. The native attachment, motion, controls, LOD and campaign gate remains false.

## October 9 - jockstrap slowdown diagnosed; candidate not installed

The active 64x40 garment does not walk on every rendered frame, but a failed
current-pose contact check triggers a complete taut rebuild. In sampled native
title play, rebuilding occurred 24 times in the first 121 garment evaluations.
The current retail game DLL remains SHA-256
`ab1f8d8e028a1239474465aa5f98faedea45860e1547aff21ad4db8d4087a1a7`,
with the exact menu-branding rollback recorded below. No retail install, push or
release was performed.

Canonical adapter source `3fe6ddc` now skips unused interior donor skinning,
skips repeated fairing on a fully certified follower pose, and returns early
when fixed sewn-edge fitting fails instead of doing a full fallback walk that
cannot change that edge. Its Base pin is `608fdb18eb4a7570afb1fd6f777e2d7eb67c86d3`
on `codex/jockstrap-perf-pin`. Base's current-pose support bounds cull distant
face/solid pairs from follower and taut-contact scans; no bound is reused after
motion. The same shared changes are on Base main `d4b00c2` for other spokes.
The pin is a local commit and branch, not yet pushed to the Base remote.

Clean private candidate DLL
`70649c9821e633890e9b23078cbd0a9eb303b4981b4fa2f842e034f2cdf0fb4d`
was built from exact source/Base commits and eight hash-validated original maps,
excluding unrelated dirty `jockstrap_worker.h`. Native owned-room run
`D:/MaleModBuilds/jockstrap-cadence-20261009/room32/runs/20261009-214836-62da7c`
closed normally without host input/focus. First title wrap cost 157.7277 ms;
the first 121 evaluations had 24 wraps, 97 follows and cumulative Draw mean
41.8728 ms. This remains too slow. Default gameplay repeatedly reports sewn
edge nonconvergence and frame 402 shows the pouch absent. The complete
attachment-integrity gate FAILS; other views, control combinations, states,
body resources/LODs, motion and campaign are unaccepted. Do not install this
candidate or claim playable performance.

Source proof: measured binding test passed; four shared x86 meridian tests and
meridian provenance hashes passed. Seven captured 32-ray poses yielded exact
byte-identical solved vertex buffers before/after taut bounds. Full Base
`tools/verify.py` is blocked by unrelated motion/CMake provenance drift.
Private rejected trials include 32-ray gameplay with missing pouch despite
7.63 ms title Draw, raw donor rendering at 1.34 ms with a large grey front
wedge, and a 1.6-unit convex-cover/interior-contact trial averaging 3.70 ms
in sampled title Draw but forming an oversized grey front bulb. The old
worker's first shared solve took 14.7 seconds. Larger seam allowances failed
other poses; a wider bounded contact refit improved some title frames but did
not restore gameplay visibility.
The unresolved work is a robust current-pose sewn boundary and affordable
rebuild/follow path with full native visual acceptance.

## October 9 - user-selected main menu stamp installed as development update

The user's replacement transparent red BIG DICK EDITION image (SHA-256
`bed0c75dbfcbb41ca4e6c7dbfc52538adfecb7e59b6f177520f9c676f1a149af`)
is now used at the saved 1280x720 placement and -4 degree rotation. The
game-derived title and blood image remains a separate loose layer. The stamp
pulses about its center over 2.2 seconds (100-102% size, 88-100% opacity).
See docs/MENU-BRANDING.md for the asset contract. Neither PNG is in Git.

Adapter source commit: `2d144e80fb1e04579e73c521926374ab6ecd8ba3`;
Base pin: `389f6c04e07b290da34a5261356c745f58f3bb1d`. Clean production
DLL SHA-256: `ab1f8d8e028a1239474465aa5f98faedea45860e1547aff21ad4db8d4087a1a7`.
Installed in `C:/Games/X-Men Origins Wolverine/Binaries/d3d9.dll` with loose
assets in `Binaries/MenuBranding`. The previous exact runtime was
`7095f63042e60295b7316b7a3fe457956fafefbe4f8e88b24dee3df51145cee3`.
Exact DLL and added-asset rollback:
`C:/Games/X-Men Origins Wolverine/WGame/ModBackups/Meridian-development-20261009-194250-919fc7/Restore-MenuBranding.ps1`.
Its ValidateOnly check passed after installation. Prior accepted runtime and
development backup chain remain retained.

Native evidence is in Base build/title-branding-production-20261009/native-evidence.json:
title/menu captures show the replacement image and usable options; a matching
committed-source sealed runtime completed 17 title wardrobe/size/state captures
and 20 grey-room attachment cases with zero reported draw rejections. Both
owned runs exited 0 without host input or focus. The production DLL itself
was installed and hash-verified but retail gameplay was not observed after
installation. The full attachment gate remains FALSE: all supported LODs,
states, views, motion and campaign transitions have not been visually accepted.
This is a development update, not a release or accepted runtime.

## October 9 - root motion candidate rejected; menu input repair verified

Wolverine source6c05893/Base389f6c0 clean sealed runtime446739b2 ran in owned
room20261009-175027-cd4fe9 with actual calibrated root contacts enabled.
Twenty-one requested views/wardrobe/state samples exported same-frame actual
solver/angular JSON and complete CPU body buffers. Native root motion is
REJECTED: extreme relative pitch -4.18rad and +2.49rad, pitch rate198.14rad/s,
and visibly backward/upward curling despite an exact welded root/link length.
Late normalization of scalar point corrections bypasses the source suspension
and soft angular stops. Keep the development branch default-off. Shared tangent
angular mobility/stop correction is being developed in the clean Base worktree;
do not install any replacement until independent numerical/native/visual gates.

Continuous actual-adapter replay preserves history through eight measured
episodes of movement/settling/control changes. Disabled old/new reports are
byte-identical. Enabled max angular rate228.419rad/s versus baseline0.390518;
fixed root/finite/exact-link/hemisphere checks alone remain insufficient.
Wolverine tests/root_joint_motion_replay.cpp and docs/ROOT-JOINT-DEVELOPMENT.md
record the source replay and rejection. Private evidence in Base build/
wardrobe-defects-20261009/root-joint-motion-proof and the room's exact run/
root-joint-inspection is ignored, not a committed capture bank. CPU buffers
are not native skinned-surface certificates. Full attachment gate is FALSE.

Menu source9b9e2f5 fixed the owned-game GetKeyState import boundary, preserving
closed/background/unrelated pressed/toggle bits and the proxy's raw polling.
Native title720 run173408-d75f4f, sealed runtime4747dbb4, reviewed six captures
with original Continue held during open-panel navigation/reset and stock Down
navigation restored after collapse. Earlier room1440 run172642-005425 independently
reviewed row/footer fit and isolated controls. The self-contained menu-refresh
review records exact source/hash boundaries. Witcher native panel QA is still
pending; layout/input proof does not certify anatomy/garments or installation.

Owned root child closed gracefully exit0; no Wolverine process remained. Retail
DLL7095f630 and prior accepted4f4900a5/exact rollback remain unchanged. No new
installation, push or release. Original maps are hash-preserved. Tank20/jeans6
remain source candidates; strict revision6 pouch failures and sharp-fold trials
are unresolved and unaccepted. Preserve unrelated dirty CPU-cloth/worker/audio
work and exclude it from every clean runtime build.

## October 9 - measured native root/contact diagnostics; replacement still rejected

Request-gated Wolverine source a3febd67/Base2c15479 compiled from clean Git
archives, excluding unrelated dirty source, with all eight original stock maps
hash-validated. Private runtime3007ae84 ran as20261009-171654-f8354c in the
owned native room. Seven default/extreme/state inputs exported actual CPU solver
stations, velocities, fixed root, returned bone-transformed thigh capsules and
interpolated solver contacts beside same-frame9002-point cloth donor buffers.
All input/hash/frame/finite checks passed. Twelve shaft stations were captured;
the first link matches restLength/11 within3e-6. The bone-transform branch was
accepted for these samples; readiness alone is not its proof. Actual collar
skin radius remains unknown, and CPU buffers are not native skinned-surface
certificates. The exact child closed gracefully with exit0. Retail7095f630
remains unchanged. Evidence lives in the ignored run/root-trace directory.

Shared calibrated root-joint candidate103829d is committed on the clean
codex/witcher-root-contact Base worktree. It retains the fixed root and rest
command, supplies contact reactions through the first link, and defaults off.
Its enabled attachment ridge remains rejected. Review identified double-counted
driven angular rates/clinical yaw; a successor and Wolverine adoption are under
development. Do not install or relabel the candidate as an accepted port.

Menu sourcec65fb9a/Base2c native title720 run172413-e8f03a now keeps stock
Continue selected while the panel adjusts and resets; after collapse the stock
Down navigation moves to Replay Mission. All rows/footer were reviewed. Native
room1440 input QA is still pending; earlier6158957 font captures remain separate.
No retail installation or full attachment gate pass is implied by menu QA.

## October 9 - rejected finite-grid garment candidate and coordinated menus

Continuing the user's FIX EVERYTHING request, with explicitly delegated Witcher
appearance/physics/fit/functionality and shared menu harmonization. Shared
geometry/contracts stay in Base; measured assets, native input/rendering and
installation stay in pinned spokes. Both delegated tasks remain in progress.

Base2c15479 and Wolverine31f94fa produced private runtime7ecd5a11, run
20261009-162842-f20d7b in the owned posterior-final-room-20261008 workflow.
The 64x40 revision6 contact candidate is REJECTED: native poses can leave the
pouch absent when a whole-triangle certificate fails. Actual9002-point contact
exports reproduced four failed constructions out of five captured cases.
The previously passing interpolated64-ray replay did not establish native
acceptance. Do not weaken the safety check or install this candidate.

Private full-normal/cell-metric/primitive-union experiments clear these five
inputs numerically, but substantial sharp folds remain in mesh review. They
are confined to ignored build directories and are not accepted shared source
or native repairs. Later smoothing/seam/chart trials are likewise rejected.
Render.bin can be stale when a pose is rejected; Contact.bin stores the actual
prepared current donor inputs. Do not equate a frozen mesh dump with the rejected
frame's drawn garment. Guide exports distinguish analytical cloth controls from
solver stations and explicitly mark missing live thigh/root/collar measurements.

Menu theme Basee514bf8 is included in2c15479; Wolverine6158957 has the final
native font scale. Both1440p room and720p title captures show readable complete
panels, one/five-step adjustment, reset and collapse. Title arrows also move the
underlying stock menu while the panel is open; the menu agent is repairing that
input leakage. These are font/control observations, not garment/attachment
acceptance. Witcher is testing a shared opt-in coupled angular root joint;
early actual mesh improvement remains offline and the attachment is unaccepted.

No new retail installation, push or release. Wolverine retail hash remains
7095f63042e60295b7316b7a3fe457956fafefbe4f8e88b24dee3df51145cee3,
with the prior4f4900a5 accepted runtime and exact rollback preserved. The owned
162842 child exited0; no audio sessions were muted in that run, so there is no
per-session restoration HRESULT to assert. Full attachment acceptance is FALSE,
including unsupported/unobserved coupled-resource/LOD/campaign coverage.

Private evidence: Base build/wardrobe-defects-20261009 and
build/menu-refresh-20261009; these are not committed capture banks. Preserve
unrelated dirty CPU-cloth/worker/audio-source work and exclude it from builds.

## October 9 - outer pec / armhole clipping repair and matched cotton (tank20)

The user supplied a native side crop showing exposed skin through the front
armhole edge. The earlier tank18 visual review missed this local defect; its
capture count did not prove cut clearance. Preserve its rounded pec contour,
original maps, topology, UV aliases, source pairs and stock skin weights.

Base clear_body_cut_band applies a uniform measured-contact translation to
selected connected cut segments, a two-ring plateau and four-ring harmonic
taper. Wolverine supplies the measured lower/front armhole mask. Only 399 of
the original 2341 vertices change, by at most 1.3494201 measured source units; the pec apex
and remote chart are unchanged. Selected rest cut vertices meet 0.30 clearance.
There are zero overturned source faces; maximum source-normal rotation remains
72.852783 degrees. Face interiors and animated clearance are not certified by
this numerical cut check. Geometry and bindings are versioned together.

The user subsequently requested a bottom hem. A folded strip follows the
original lower cut around the complete waist: measured width 1.15, thickness
0.12 and outward fold 0.16. It adds 2102 vertices / 872 triangles with exact
interpolation donors from the retained 2341-vertex / 4364-face original sheet.
Original sheet topology/UVs/skin/source pairs remain as an unchanged prefix;
new hem corners carry three source-sheet donors and barycentric weights.
The maximum angular sampling gap is 9.6773 degrees. Native hem appearance
was inspected from front/side/rear and in movement. No new pixel texture is
introduced. New hem interpolation discards at most 0.007844 skin weight after
retaining four influences; sums are 255. Shirt rendering work increases with
the added geometry; runtime performance parity has not been certified.

The user also requested matching the jockstrap to the tank. The Wolverine
adapter measures the original cloth UV footprint (312231 diffuse texels),
uses its robust per-channel median sRGB (192,187,181), and decodes to linear
RGB (0.527115126,0.496932995,0.462077000) to match the stock sampler. The
existing shared FabricStyle contract supplies ribbing and red/blue trim;
only its cotton color is calibrated. Pouch, waistband and straps all use it.
Original stock texture bytes and tank20/jeans6 geometry remain unchanged.
Other adapters adopt the shared palette contract with their own measured
material samples; Wolverine texture calibration remains in this spoke.
Deterministic authoring replay and unchanged geometry/UV headers pass.

Runtime source: 601f8934c0978b3bc34f1dec11d3ba071922e707.
Exact Base pin: cbe542f979c52233524bd2fed18bd795e6b68361.
Clean production DLL SHA256: 28f4a950ac1fc735fb442dc097d053268d4943b4f8ea43c82b105c921e1d2f83.
Sealed native derivative SHA256: 53b8150543c49e2afcacbbcf213935b8b0c22d4c4087ccabb374f28b57e2f287.
Unrelated dirty development is excluded. Jeans6, eight original maps, shader
constant restoration, neck visibility protections and stock skin weights remain.
Other spokes adopt the shared helper through their own pins and measured masks;
Witcher remains paused.

Offline: 36 Python garment tests, five targeted C++ attachment/hinge tests and
provenance verification (516 files / 185 arrays) pass. Lineage comparison with
tank18 confirms the retained original sheet topology, UVs, aliases, source
pairs and skin weights. The title harness initially hit a transient log-file
sharing lock before any capture; bounded log-read retries then completed
all 17 cases. The harness change does not alter the runtime binary.
Native: 61 reviewed images (15 wardrobe/pose, 5 tank close-ups, 4 matching
front/side/rear/oblique views, 20 sampled attachment and 17 WStart tank images). Both owned runs exit 0 with owned audio restored, no
host keyboard/mouse/focus use, and zero recorded draw/state failures. The side
and moving oblique armhole views were inspected against tank18.

The full attachment gate remains FALSE. All coupled shapes, both body
resources/LODs, face collision, native damage/shadow parity and campaign
transitions remain unqualified. Pouch faceting and native shadow patches remain in sampled rest/extreme states; the
jump capture clips the head/upper collar at the owned camera boundary.
Candidate not installed, pushed or published. Retail DLL remains
7095f63042e60295b7316b7a3fe457956fafefbe4f8e88b24dee3df51145cee3.
Exact rollback: C:/Games/X-Men Origins Wolverine/WGame/ModBackups/Meridian-development-20261009-083934-46918e/Restore.ps1.
Private review/evidence: MaleMod/build/pec-edge-20261009/review.html and
native-evidence.json. Licensed geometry and captures remain ignored.

## October 9 - tank follows the actual pec surface (recipe18)

The user rejected raised mountains over the pecs and the attempt to reduce
them by bounding an expanded envelope. The earlier native capture counts were
sampling evidence, not user acceptance of the clothing shape. Tank12 is
rejected for this fit; the intermediate tank13 is superseded and uninstalled.

Base now supplies wrap_body_surface: closest points on finite measured target
triangles, barycentric body bindings, and 10 passes relaxing the three-dimensional
displacement on the alias-welded garment graph. It uses the complete current
torso rather than the incomplete skin patch beneath the original outfit.
Original mesh topology, UVs, normal aliases, source pairs and skin weights are
unchanged. The original fold chart remains the input; cut positions move with
the fitted body and body bindings are regenerated. Max displacement 4.1761592;
zero overturned source faces; maximum source-normal rotation 72.852783 degrees.
The 0.72 clearance is a target before relaxation, not a final collision proof.

Wolverine runtime source: fe330ba75b3e3684e2b597fb517894958e20f5b9.
Exact Base pin: 014e57a2d659298cd3126482a2573b2087cabaa6.
Clean production DLL SHA256: 242378e64d6effcb2ce0b0423f84c0fcbcd3bc48fe3be0b3645ed5b35a954afa.
Sealed native derivative SHA256: c9dec7dfaa594f8a63749fb6038884c91e778d63cc38e6d5080ba37a4f3df9ff.
No unrelated dirty worker/Base development is included. Original eight maps,
shader-constant restoration remain. Coverage is now an explicit visibility
footprint, with the radial depth constraint omitted in mask coverage, seven interior
witnesses and a 1-unit cut band. Body positions/depth state are unchanged. The footprint is restricted to the
observed torso membership/height patch in body resource 0 only, so remote
arms cannot be hidden. Body resource 1 (exposed neck/head) is preserved fully.
Tank16/17 retained a small oblique neck hole. A shirt-off diagnostic confirmed
that body resource 0 also supplies its upper neck band. Faces touching measured
Z 130 or above are now preserved in that resource, alongside full resource 1.
Tank15 was rejected for masking forearm skin before that patch restriction.
Tank14 was rejected for standing-pose skin clipping before this mask repair.
Jeans6 geometry, belt and bounded secondary motion are unchanged.

Offline: 32 Python garment tests, 5 targeted C++ attachment/hinge tests and source
provenance verification (516 files/185 arrays) pass. The private lineage audit
checks topology, UVs, normal aliases, source pairs and skin weights byte values.
Native: 17 WStart samples (20261009-123712-37c6c1); 15 wardrobe/
pose samples, 20 sampled attachment cases and 5 close-ups (20261009-122517-fca4df).
Front/side/moving oblique shirt shape and the native tank scene were reviewed;
both owned runs exit 0, restore owned audio and report zero draw/state failures.
The jump frame clips the head/upper collar at the camera boundary. Extreme
legacy pouch faceting remains; the 20-case matrix is not complete acceptance.

Full attachment gate FALSE: all body resources/LODs, all coupled shape/rest-angle
cases, grazing-face/full cloth collision, campaign transitions and full native
damage/shadow parity remain unqualified. The candidate is not installed,
published or pushed. Installed SHA256 remains 7095f63042e60295b7316b7a3fe457956fafefbe4f8e88b24dee3df51145cee3.
Exact retained rollback: C:/Games/X-Men Origins Wolverine/WGame/ModBackups/Meridian-development-20261009-083934-46918e/Restore.ps1.
Private review/evidence: MaleMod/build/tank-pecs-20261009/review.html and
native-evidence.json. Licensed geometry, captures and pixel maps remain ignored.
Other spokes adopt the shared fitter through their own pins and complete
measured body surfaces; Witcher remains paused.

## October 9 - tank shading/collar and full-waist garment volume candidate

The user reported black anatomy in WStart, collar fit artifacts and requested
shallow fly/belt depth with the original belt wrapping the whole waist. Shared
garment shells, localized chest expansion, bounded stock-cut rounding and
conservative cut visibility live in Base; Wolverine owns measured licensed
geometry, original maps, observed skin palettes and native rendering. All other
spokes adopt those helpers through measured inputs and pins; Witcher is paused.

Runtime source: ed2ebf1013e17fe91b18a8c1d1a6d0a4403713d1.
Base pin: 8f45949f146f1ce866fc8ac35682be3f76ef585a.
Clean production DLL SHA256: 2d3fc98213fd4541d8a7ed945d4f1eef4f017c83f486892027f3b74e77b0bb50.
Sealed native derivative SHA256: 6d56e44131c718f5551fb1fb1ee926afb4654d6b3cd63e4631810d7ac93b5216.
No unrelated dirty worker/Base development is included in either build.

Tank12 retains original cut corners, folds, UV aliases and source skin/pair
lineage, with bounded refinement of97 new cut midpoints and posed normals.
Its localized field preserves source Y/Z; no source face is overturned.
The corner-only body mask was rejected after a3840 native close-up showed
black neck triangles. The replacement checks edge/interior witnesses and
protects a2.5 measured-unit band around welded cuts. This retains skin near
the neckline without changing body/anatomy positions or topology. Empty body
mask sections are explicitly represented; the first empty-array build failed
compilation and was corrected before native qualification.

The black WStart anatomy had a separate native state cause: deferred dog tags
left upper bone/LocalToWorld constants holding tag transforms. Explicit full
256-vertex/224-pixel constant restoration fixes it. Native depth/cull/light
behavior and original skin maps remain; diagnostic-only probes were removed.

Jeans6 adds shallow0.12-unit fly walls and0.22-unit leather depth/0.24 outset.
The original leather UV chart wraps the waist, splitting at the open fly.
Original buckle dimensions and donor/skin/UV lineage are retained. Source UV
error stays below1e-9;2880 angular samples cover the closed belt. The prior
neater155-degree fly/nine-unit half-width and bounded3-degree flap/2-degree
open belt-end motion are retained.81 numerical combinations passed with zero
pin displacement and no face reversal. Original eight stock maps are unchanged.

Clean pinned Base verification passed516 imported files/185 source arrays;
27 Python garment/cut/binding regressions and five x86 numerical tests passed.
Native title run20261009-101631-1f714d captured17 cases. Owned grey run
20261009-101817-cad625 captured15 wardrobe,20 attachment,9 size/fit,16 walking
and5 front/side/rear/oblique close-ups at1920x1440. All82 explicit samples were
reviewed within their recorded scope. Seven scoped motion samples stayed
within travel limits. Zero reported draw rejection/state mismatch. Both runs
exited0, restored owned audio with HRESULT0, and used no host input/focus.
The revised collar has continuous exposed neck skin in the reviewed close-ups;
native rear views show the original belt continuing across the waist.

Full attachment gate remains FALSE. Campaign transitions, every body resource
and LOD, and every coupled shape/rest-angle/motion case are untested. Extreme
legacy pouch faceting, full collision and stock UE3 damage/shadow parity remain
uncertified. Sampled capture completion is not visual acceptance of the full
invariant. No new runtime is installed or published. Retail remains exactly
7095f63042e60295b7316b7a3fe457956fafefbe4f8e88b24dee3df51145cee3.
Retained exact rollback: C:/Games/X-Men Origins Wolverine/WGame/ModBackups/Meridian-development-20261009-083934-46918e/Restore.ps1.
Production installer ValidateOnly passed source/pin/material/native/baseline
checks without changing files; explicit development selection is still required
if proceeding before full acceptance. All accepted backups are retained.

Private evidence/review: Base build/wardrobe-volume-20261009/
{native-evidence.json,review.html,review-assets.json,native-final4/provenance.json}.
Canonical production build: Wolverine build/wardrobe-volume-final4.
Source/receipts are committed locally; licensed geometry exports/pixel assets,
capture banks, binaries, save/settings/audio and review output stay outside Git.

## October 9 - user-requested installation of revised stock jeans

The user requested install after reviewing the narrower revision5 fly, original
open belt/buckle/textures and restrained flap/belt physics. Installed the clean
production runtime, with the full attachment gate explicitly still FALSE.
This selected development update does not mark it accepted or publish a release.

Runtime source: 4f6f137b94484ca70e20009f1307f384bd34cb25.
Base pin: 8553909f0b9b4adc9712747f791622aa82173682.
Installed: C:\Games\X-Men Origins Wolverine\Binaries\d3d9.dll.
DLL SHA256: 7095f63042e60295b7316b7a3fe457956fafefbe4f8e88b24dee3df51145cee3.
Exact prior DLL: 483a555e6dba3d87ee4be33cf063a083090fe50c22d0eb064fdfd98699922f69.
Rollback: C:\Games\X-Men Origins Wolverine\WGame\ModBackups\Meridian-development-20261009-083934-46918e\Restore.ps1.
The previous chain to accepted baseline4f4900a5 was independently verified.
Installer preflight checked the native sampled20-case receipt and65 reviewed
captures, source/pin identities, production-only build flags, cooked packages
and managed materials. Atomic replacement, installed checksum, rollback source
and 397 settings/save/audio files passed verification. Game was closed.
Retail gameplay after this install has not been observed; the prior sealed
native run remains the recorded motion/garment evidence. manifest.json and
published Beta2 remain unchanged. Restore development updates before using the
Beta2 uninstaller. All backups are retained. No source push or release requested.
Private installation receipt: Base build/jeans-motion-20261009/installation.json.

## October 9 - tighter open jeans and restrained secondary motion

User requested bringing the open fly flaps inward, keeping the original belt
open, and adding small motion to the fly and belt ends. This supersedes the
revision4 opening; preserve the original licensed denim/leather/buckle maps.

Runtime source:4f6f137b94484ca70e20009f1307f384bd34cb25.
Base pin:8553909f0b9b4adc9712747f791622aa82173682.
Jeans revision5 narrows the source fly half-width14->9 and folds it back
145->155 degrees. Closed variant arrays remain identical. Source material UVs,
face donors, interpolation weights, boots and the rigid separate buckle stay.
Shared bounded hinges and continuous seam/belt-band weights live in Base.
Wolverine measures stock rig motion, calibrates source-unit forcing, advances
once per render frame and reconstructs native normals with position aliases.
Denim travel<=3 degrees, original upper belt ends<=2 degrees; buckle shape is
rigid. This is restrained secondary motion, not a general cloth collision solver.

19 Python garment tests, SDK-free hinge test and five focused CTest cases pass.
Clean pinned provenance passes516files/185arrays. The81-combination offline
motion audit has zero pin displacement, no overturned triangles, maximum
rest displacement0.703816 source units and buckle distance error1.51e-14.

Clean production DLL:canonical build/jeans-motion-final5, SHA256
7095f63042e60295b7316b7a3fe457956fafefbe4f8e88b24dee3df51145cee3.
Clean native derivative SHA256:
60e41aafa9236fad9e947d0552c7dd612b0418d2babaa754cf603be290aefd59.
Both exclude unrelated dirty worker code. Native run20261009-081543-713150
reviewed65 captures:15 wardrobe,20 attachment,9 jeans sizes,16 walking/settling,
and5 extra views. Recorded motion responds to actual rig changes and remains
bounded. No reported jeans draw failure or state mismatch. Child exit0, scoped
audio restoration HRESULT0, host input/focus untouched.

Full attachment gate remains FALSE: general garment/body collision, all true
oblique shape/state/resource/LOD views, campaign transitions, dedicated crouch,
shadow/damage parity and campaign cadence are not certified. Existing extreme
pouch faceting/accessory distortion remains. Some nominal oblique room cases
actually reached side/rear views; do not count their labels as oblique proof.

Retail DLL remains SHA256:
483a555e6dba3d87ee4be33cf063a083090fe50c22d0eb064fdfd98699922f69.
No retail installation, push or release. Prior accepted runtime and rollback
chain remain. Private Base evidence/review lives in build/jeans-motion-20261009;
the prior room DLL is saved there as prior-room.dll, SHA256
f401894adc42ab8158607e6fab5f2aed2074de77bdc8ea0429a852f6a5fc0350.
Shared adoption:other spokes pin Base and supply measured hinges, source-space
motion calibration and licensed materials. Witcher remains paused.

## October 9 - original clothing refit corrected, development candidate

The user rejected the first installed clothing appearance and requested the
original tank/jeans refitted to the larger chest, including the original belt
and an open version. Preserve the stock look; procedural cotton/denim is
superseded. The retail first-attempt DLL remains installed only because the
mandatory attachment gate is incomplete, not because its appearance is accepted.

Wolverine source:cccde407c62fe3afbf8445891707901e5526f5dc.
Base pin:d49d42c0d0d93727fb5876c697e152cc559499a6.
Tank revision9 retains stock cut heights, armholes, folds, source pairs and UV
aliases using a shared smooth section offset. Revision8 was rejected for its
jagged native neckline/shoulder folds; its offline comparison found509 faces
rotated beyond90 degrees. Revision9 has zero, maximum25.7941 degrees. The
exporter now refuses those source-face reversals. Outward envelope support is
bounded by its normal-angle contract; full grazing-face clearance is not certified.

Jeans revision4 retains the stock mesh, boots, leather belt and separate buckle.
The open fly keeps the buckle with one proper rigid rotation, preserving its
shape instead of shearing it with the cloth envelope. All8 original licensed
DDS maps are hash-validated and embedded locally; no stock pixels enter Git.
Shared fitting/accessory math lives in Base. Wolverine owns observed assets,
rigs, GPU resources and lighting. Witcher remains paused; future spokes adopt
these shared functions through tested pins and measured character inputs.

Clean production build:canonical build/stockfit-final9, SHA256
f7d78be9abc65ac1f46a8e8104fe68102e5b8908838fafc3ad882fb7965f03b3.
It excludes unrelated dirty worker code and private factory/input/origin hooks.
Clean native derivative SHA256:
f401894adc42ab8158607e6fab5f2aed2074de77bdc8ea0429a852f6a5fc0350.
18 Python regressions, clean pinned provenance516files/185arrays,45-file source
room recipe and byte-identical tank/jeans recipe round-trips pass.

Owned run20261009-074328-07fea3 reviewed15 wardrobe,20 attachment and9 jeans-size
captures. The geometry overlay's runtime inputs were compared against the final
clean derivative: no runtime-source/header differences. Exact final derivative
run20261009-075303-179e2f reached native gameplay and reviewed closed/open front
captures. Both children exited0 and restored scoped audio with HRESULT0. No
reported garment draw failure or GPU state mismatch; host focus/input untouched.
Private receipts and embedded8-image review:Base build/stockfit-20261009.
The46 reviewed images include the two final-build captures.

Full attachment gate remains FALSE. Accessory fan distortion occurs in some
combined-min/width-max poses; existing extreme pouch faceting remains. The jump
capture cuts off part of the upper body. Block remains standing, not a certified
dedicated crouch. All coupled resources/LODs/campaign transitions, grazing cloth
clearance, native damage/shadow parity and human/FPS acceptance remain incomplete.
No retail install or release. Installed retail SHA256 remains
483a555e6dba3d87ee4be33cf063a083090fe50c22d0eb064fdfd98699922f69.
Its exact035023-48840b rollback and accepted baseline chain remain retained.
The source changes are local commits, not pushed. Unrelated Base and Wolverine
worker development remains dirty and excluded from the clean builds.

## October 9 - independent tank top and closed/open jeans installed

F6 now exposes Top (Naked / Tank Top) independently of Bottom (Naked /
Jockstrap / Jeans / Jeans (open)). The measured stock Alkali tank is refitted
to the enlarged chest and follows current body deformation. Its fitted surface
also drives rendered dog-tag clearance. Closed jeans render the measured stock
trousers/footwear and hide anatomy and clinical-fluid rendering; simulation
continues. Open jeans retain anatomy and have two authored outward fly folds.
Denim/cotton use native light inputs and restore GPU state. Fixed folds follow
the existing skeleton without another cloth simulation or reduced cadence.

Runtime source:027628d3acabd98a973a9ac8c47594f03b736581.
Exact Base pin:45ca775a2a4fe2e748ec98966727c1702864928b.
Installed DLL SHA256:
483a555e6dba3d87ee4be33cf063a083090fe50c22d0eb064fdfd98699922f69.
Destination:C:/Games/X-Men Origins Wolverine/Binaries/d3d9.dll.
Clean committed build:build/costumes-stable. Private factory/input/origin and
unrelated dirty worker/Base work were excluded. Manifest remains Beta2; this
is the user's requested development update, not a published release.
Actual rollback to C8D61924 was verified, then the update was reinstalled.
Final exact rollback:
C:/Games/X-Men Origins Wolverine/WGame/ModBackups/Meridian-development-20261009-035023-48840b/Restore.ps1.
Restore validation passed;397 save/settings/audio files were preserved. The
prior development/accepted baseline chain remains intact. Restore development
updates before invoking the Beta2 uninstaller.

Source/offline:16 Python regressions, standalone MSVC wardrobe/contact tests,
and clean pinned Base provenance (516 files/185 arrays) passed. Final tank
revision6 and jeans revision2 headers reproduce byte-for-byte from licensed
stock exports and pinned Base recipes. Shared preference, torso fitting,
radial coverage and fly partition math live in Base; native bones/materials,
GPU buffers, controls, extraction and installation remain in this adapter.

Native derivative SHA256:
2fac99179e21088c372eb51750982317f4fd953bb25b96b737aecc577cedcc42.
Owned grey run20261009-033739-611f95 completed15 wardrobe cases,20 attachment
samples and9 jeans-size cases. All44 captures were inspected, including eight
wardrobe combinations, front/side/oblique/rear and stride/jump/landing. No
reported draw failure/state mismatch; exit0. Title run20261009-034833-c3f317
exited0; upper-body shirt was blue-lit, tag residual0/limited0 in the sampled
log. Title jeans were outside the camera frame. Host input/focus untouched.
Private receipts:Base build/jeans-20261009/{native-evidence.json,
install-receipt.json}; completed logs/captures are in the named owned runs.
Repository-only room recipe inventories45 files, including Test-Costumes.ps1
and Test-JeansFit.ps1. It stays outside release assets.

Full attachment gate remains FALSE. Every coupled shape/resource/LOD/campaign
transition is not covered. Some shirt edge faceting and extreme pouch faceting
remain. The Block size samples stayed standing and do not certify largest-size
crouch recovery. Garment shadow silhouette/receiver fidelity and native
accessory rigid-body collision are not certified; dog-tag correction is in the
rendered pose. No human retail gameplay or FPS parity claim. Keep exact
rollback and the accepted runtime. See TANK-TOP-COSTUME.md/JEANS-COSTUMES.md.
Witcher remains paused; future spokes consume shared modules through tested
pins and supply their own observed assets, bindings and native validation.

## October 9 - bounded pouch spike repair installed for development testing

The user identified severe spikes around the testicles after rejecting the
41c5c2a7 update. Retail was restored exactly to5df44248 first. The old contact
projection could divide by a near-tangent slope, miss an oblique separating
plane, and publish a partially changed failed repair. A longitudinal metric
also missed transverse spikes (fresh all-max replay reached45.42 source units).

Shared Base now supplies exact triangle support directions, a common convex
cover, bounded sampling corrections, transactional repair, immutable current
pole, and longitudinal/transverse fairing. An anchored affine chart preserves
the current tip's transverse location while avoiding the folded-tip polar
chart. Cloth and collision support transform together; corrections and complete
certificates are checked in physical render space after inverse mapping.
The adapter supplies current skin/pressure extents. The bounded posterior guard
was isolated from cloth first, then re-enabled for combined native checks.

Wolverine production source:f838a9d8dfed717d9308d9bf3efe30623f7d24e9.
Tested Base pin:e31b222723aa942d3e15fd648689f9987d3ca9fb.
Installed production SHA256:
c8d61924b1fb334b175c684fb267e083b42e390a96544e07417d4f4b23f3dc35.
Destination:C:/Games/X-Men Origins Wolverine/Binaries/d3d9.dll.
Clean build:canonical Wolverine build/cover9-20261009. Dirty worker/CPU cloth
work and private factory/world-origin/input code were excluded.32rays,24rows,
bindingrevision5, fixed trim, UV lineage, materials and physics cadence remain.
Other spokes adopt shared headers through tested pins; Witcher remains deferred.

Native sealed derivative from the same source/pin:
be045a15e93906cbe3f7274993c7c683339f81fd45dfba525c78f7c39c79968b.
Base build/posterior-final-room-20261008/run20261009-003149-1222c2 completed20
sampled matrix cases with zero reported draw rejection,38 unpaused default/max
jump/landing/run captures including camera-facing runs, and24 sampled maximum
naked/clothed recovery captures. Reviewed front/side/oblique and motion images
show no long needle branches; the side envelope is rounded instead of the
centered-pole candidates' box flare. Block is an alias, not a dedicated crouch;
actual crouch-like landing poses were sampled. Child exited0; host input/focus
were untouched and owned audio sessions restored. Evidence, review hashes and
installation receipt:Base build/cover9-native-20261009. Source-only room recipe
now inventories43 files; Test-PouchMotion.ps1 reproduces the unpaused cases.

Source/offline:five assertion-enabled MSVC x86 tests and eight clean CTest
cases passed, including original collar/root/motion regressions. Clean Base
provenance passed516 imported files and185 arrays; measured binding revision5
and the source-only recipe passed. Earlier22 Python guide tests passed before
the anchored C++ change; those tests are not a native geometry acceptance claim.

Rejected iterations remain private: first convex candidate had two native draw
rejections/undersized guides; centered-pole candidates had a box flare. Removing
only pinned contact faces did not solve repeated rebuilding. Uncertified display
reuse now has relative-pose and movable-face stretch/orientation budgets; it
moves with the current physics every frame and rebuilds on larger changes.
Uncertified reuse is never relabeled a collision pass. A stale startup log caused
one input-ack abort before cases; final checks waited for a fresh gameplay receipt.
One earlier diagnostic run reached its900-second bound (exit124), not a native
crash. Final combined run exited0.

Last cumulative mixed-room sample:2521attempts,78full wraps,1474followed,
969transported,2335uncertified. Draw mean8.1692ms/max58.7812ms; last inclusive
physics window20.801ms/peak42.552ms. Phases overlap and this is not FPS or an
A/B performance pass. Meaningful CPU cost/hitches remain. Extreme pouch
faceting/broad envelopes remain, and one default front stride shows thigh
occlusion/clipped cloth. Prescribed-edge/body contact remains uncertified.
Full attachment gate is FALSE: every coupled shape/body-resource/LOD, campaign
transition and continuous human gameplay is not observed. Do not claim complete
spike elimination or release acceptance from these sampled images alone.

The user-requested development install preserved397 checked settings/save/audio
files and managed packages/materials. Actually installed, restored to5df44248,
then reinstalled; final DLL hash and exact rollback validated. Final rollback:
C:/Games/X-Men Origins Wolverine/WGame/ModBackups/Meridian-development-20261009-003927-86b339/Restore.ps1.
That restores5df44248; the retained204636-da2311 transaction then restores the
accepted Beta2 DLL4f4900a5. Neither backup is discarded. manifest.json and the
published Beta2 release remain unchanged; restore development updates before
using the Beta2 uninstaller. No game was launched over the human host.

## October 8 - retail update rejected by user; exact rollback performed

The user reports the 41c5c2a7 runtime is "unplayably bad now". This supersedes
all previous sampled grey-room results: source tests and paused/rest captures
did not establish playable retail behavior. Do not reinstall that candidate
or describe the posterior recovery / spike changes as accepted.

The game was not running. Executed the final game-owned exact Restore.ps1 at
C:/Games/X-Men Origins Wolverine/WGame/ModBackups/Meridian-development-20261008-221608-a6091a/Restore.ps1.
Verified installed DLL restored to
5df442488816ab89b161c69574b22140e35b7e21a4723f7248882de2e9299518,
production source61fab4314709278d95cd3ac5412709f8a3929125 / Base6d6f113.
The transaction state is Restored. Rollback replaced only d3d9.dll, leaving
current personal saves, settings and audio untouched. Prior development runtime
is restored; no new human gameplay acceptance has been observed. Beta2 exact
rollback remains available through the older204636 transaction.

Private failing retail log retained in Base build/rejected-retail-20261008.
At all four size controls100, state2/style1, its inclusive CPU phase samples
show physics26.446ms mean and gameplay surface21.997ms mean, with sizeable
peaks. These phases may overlap and are not FPS measurements or a causal A/B
comparison. At361 chart attempts:120wraps,107followed,134transported,132uncertified;
a sampled correction reached29.893 source units. This is evidence of unresolved
cost/contact behavior, not proof that either new component alone caused the
user's complaint. Similar historical physics costs also exist in the old room.
Specific visible symptom was requested; not yet supplied at this checkpoint.

Next repair must isolate new posterior recovery from new cloth resampling /
fairing, compare equal unpaused inputs and frame distributions against the
restored source, and inspect continuous movement rather than only rest poses.
Keep the restored runtime installed until the replacement passes attachment,
continuous motion and performance checks. This rollback does not revert Git
algorithms; main still contains the rejected candidate source for diagnosis.
Unrelated dirty development remains preserved.

## October 8 - pouch spike and all-max posterior recovery development update

User reported pouch spikes around the testicles and suspended contents trapped
behind the glutes after crouch/stand with Overall/Width/Length/Scrotum all100.
Base supplies shared axial row alignment, coupled neighboring correction lifts,
re-tautening, conservative reversal fairing and one-sided anterior capsule math.
Wolverine consumes tested Base2909474bfe838c5c298abcef23f484e0229938a9.
Its measured thigh/pelvis adapter relinquishes rear contact/friction to bounded
recovery, shifts history with projection and removes only inward relative normal
velocity. Suspension, rod/pair/orientation mechanics continue.32rays,24rows,
revision5 binding, fixed trim, UV aliases and240Hz/24iterations are unchanged.
See Base docs/MERIDIAN-SPIKE-AND-POSTERIOR-REPAIR.md and Wolverine
docs/NATIVE-POUCH-AND-POSTERIOR-REPAIR.md. Witcher remains deferred.

Clean production source:2b5e829b84b68669f3250dfba53c4a8f173bdf9c.
Installed retail DLL:41c5c2a74c7f9b3421b0711c4ecbeb73ae186c9d72a24d741e5b2c51084b82e5.
Previous development DLL:5df442488816ab89b161c69574b22140e35b7e21a4723f7248882de2e9299518.
Final exact rollback:C:/Games/X-Men Origins Wolverine/WGame/ModBackups/Meridian-development-20261008-221608-a6091a/Restore.ps1.
First update was actually restored to the previous SHA and reinstalled; final
rollback validation passed. 397 protected settings/save/audio hashes are unchanged.
Accepted Beta2 DLL4f4900a5 remains retained in the previous204636 backup;
restore this update first, then that original update to return to Beta2. Its
release manifest, three cooked packages and material textures remain unchanged.
No private input/factory/origin/capture/grey package was installed. This is a
user-requested development update, not an accepted or published release.

Source/offline: five assertion-enabled source tests, eight clean MSVC x86 CTest
cases,22Python guide/surface tests and import/provenance516files/185arrays passed.
Sixteen discontinuous private pose samples reduce worst local-return measure
4.04348->0.99914(75.3percent); formerly worst transported pose4.04348->0.35568.
This is not complete spike elimination or FPS parity. A full-solver synthetic
crouch/stand plus forced-trap fixture remains rearward with recovery disabled
and recovers forward with it enabled. Native folding evidence is separate.

Final sealed derivative:cb89e23acb2d75e53c528f218118ea749f86782d5335d7639a94e36ef8fe3359.
Owned run20261008-220244-45b849 completed20sampled cases and24motion captures,
with zero reported live-pose/draw rejection, normal audio enabled and exit0.
All four controls100: two naked and two clothed jumps, visible deep landing
crouches and subsequent rest; reviewed rest supports remained anterior. Front,
side and oblique maximal naked/clothed attachment was inspected. Block alias
showed standing here; it is not a dedicated observed crouch action. No new
obvious attachment discontinuity in these sampled views; full gate is FALSE.
Last reviewed cumulative sample:4081attempts,1277wraps,2691followed,113transported,
111uncertified; Draw mean5.6233ms/max21.7786ms. Mixed-case CPU submission, not FPS.

Failures retained: three preliminary8a291e7 sealed launches exited3 at legacy
XAudio2_2+0x2521c before gameplay (including-nosound); old baseline started,
same candidate retry and final candidate started successfully. Cause unresolved.
One room DLL copy was refused because close.request is asynchronous; hash stayed
4cec. Subsequent mutations waited for exit0/no child. Initial matrix omitted
Length as1 because PowerShell gives scalar objects intrinsic Length=1; explicit
authored-property checks corrected it and the matrix was rerun. Initial motion
capture helper checked before completion; bounded receipt wait fixed it and all
24frames were recaptured. A too-long production export path failed before build;
final clean production output uses canonical build/post2-20261008.

Private proof: Base build/posterior-final-native-20261008/{provenance.json,
native-evidence.json,install-receipt.json}, build/spikes-20261008 and
build/posterior-20261008. Source recipes persist in Git; generated rooms, poses,
captures, dumps, packages, settings and audio are excluded. Owned children are
stopped; input/focus stayed in the owned station and scoped audio was restored.
Uncertified continuity fallback/extreme faceting, complete coupled control/body
resource/LOD/campaign and tank coverage remain unaccepted. No campaign check,
full attachment acceptance or new release is claimed. Unrelated dirty CPU-cloth
and worker development was preserved and excluded from compiled source.

## October 8 - main integration and requested retail development installation

User requested pushing the current work to main and installing in the actual
game. Shared meridian following/contact/analytic rig/material and anterior
envelope math are committed in Base. Wolverine consumes exact tested Base
6d6f113387f6a46bb69461a2708dd4f30a09d538 through its lock; measured binding
revision5 is tracked with donor IDs, frame offsets, UV aliases, support controls,
topology, source hashes and private-input omissions. The normal runtime enables
the32-ray garment for clothing style1 without an environment opt-in. It uses
the existing current physics pose every frame; walking rebuilds invalid wraps.

Runtime source commit: 61fab4314709278d95cd3ac5412709f8a3929125.
Installed DLL SHA256: 5df442488816ab89b161c69574b22140e35b7e21a4723f7248882de2e9299518.
Destination: C:/Games/X-Men Origins Wolverine/Binaries/d3d9.dll.
Retained accepted DLL: 4f4900a5e70ce9bb127b46c3d7fe57ef74ffeace8a5ae704d3da1eff6e2ba9a3.
Final exact rollback: C:/Games/X-Men Origins Wolverine/WGame/ModBackups/Meridian-development-20261008-204636-da2311/Restore.ps1.
The first installation was actually rolled back to the accepted hash and then
reinstalled; final rollback validation passed. Saved settings, saves, audio,
textures and cooked packages were verified/preserved. No sandbox package,
private factory, room-origin override or automatic input hook was installed.
This is an explicitly selected development installation, not a new published
release or full attachment acceptance. manifest.json remains the Beta2 release
identity; restore this development update before using the Beta2 uninstaller.

Clean committed production build and provenance are retained under canonical
Wolverine build/meridian-production-20261008. It excludes the unrelated dirty
jockstrap_worker.h edits and all dirty overlays. Later installer/documentation
commits do not change this runtime source identity. Base provenance verification
passed from a clean pinned worktree:516 imported files and185 source arrays.
Seven MSVC x86 tests passed (four meridian tests, collar, root transition and
original motion filter). Twenty-two Python guide/surface regressions passed.
Anterior recovery fixture reproduced the posterior trap with recovery disabled
and recovered with it enabled; this is numerical evidence, not native approval.

Native sealed derivative from that exact source/pin:
4cec86c54ad317183af7fb8ebd2d90c8cde214a89246eb8e69295b59989b1af9.
Base build/production-room-20261008/run20261008-203807-10d843 completed18 sampled
cases with zero reported draw rejection/state mismatch and exited0. Default,
minimum/maximum and front/side/oblique naked/clothed views were inspected; a
rear jump/landing sample was captured. The first nonpaused moving capture was
not labeled by the existing helper; paused motion was recaptured successfully.
Title run20261008-204408-433b58 exited0 and captured the upper body, with the
pouch outside the frame. All automated input/focus stayed in the owned station.
Private evidence: Base build/production-native-20261008/{provenance.json,
native-evidence.json,install-receipt.json}; numerical fixture in
Base build/production-anterior-20261008. These are not committed capture banks.

Full attachment gate remains FALSE. Every coupled shape/body-resource/LOD and
campaign transition is not covered. Extreme cloth faceting and uncertified
continuity fallback remain; front moving attachment and full tank garment
appearance are not certified. No retail gameplay/FPS parity claim is made.
Retain the accepted DLL and exact rollback. Unrelated legacy CPU-cloth/worker
development was preserved separately, not included in this runtime build.

## October 8 - anatomy-follow prototype installed and launched for human test

User requested launch of the current-frame anatomy-follow build. The prior
prototype PID19380 was closed gracefully; no forced termination or host
keyboard/mouse input. Once it was closed, the sealed grey room reached native
gameplay. The earlier pre-device exits were concurrent with the human copy;
no startup crash or accepted native pass was inferred from those exits.

Installed developer runtime: 7b6cdd573739ea6482b728401cf5c253fab9bdfd7031e3cd0ff9fab9390997df.
Private receipts: Base build/follow-20261008/{candidate6,native-evidence.json,
install-receipt.json}. Native run20261008-194646-eba134 completed18 matrix
cases with zero reported draw rejections and exited0. Front/side/oblique naked
and clothed views plus walk/jump/landing captures were reviewed. Normal-size
attachment has no obvious new discontinuity in these sampled views; this is
not the complete attachment gate. Extreme garment fit/faceting persists.
Last cumulative sample:721 attempts,371 wraps,268 followed,82 transported,
78 uncertified; Draw mean5.7636ms,max32.2246ms. This mixed-case CPU submission
sample is not FPS/performance parity. Cached following was observed; human
assessment of responsiveness and lighting is pending.

Only the unaccepted MeridianPrototype was updated. The previous25dc0842 DLL,
manifests and native evidence are retained at
rollback-performance-20261008-195218.
Restore validation passed. WolverineLive.ini and TeachingFluid.ini were
preserved by exact update-time SHA256. Retail4f4900a5 and accepted runtime
remain unchanged. Human launch PID6460 has automatic input,
pause and timeout disabled. Enter then Continue; F6 controls. Do not drive or
replace that running human instance. No source commit/push/release.

Shared implementation remains Base docs/MERIDIAN-FOLLOW.md and SDK-free
meridian_follow.hpp. Wolverine owns its measured frames, current native pose,
UI/scene invalidation, rendering and installation. Source16aff/Base99ff plus
named hashed overlays, unchanged32x24 revision5 topology and full cadence.
Full coupled control/body-resource/LOD/campaign acceptance is still incomplete;
uncertified legacy fallback and tank cloth visual acceptance remain unresolved.
Witcher remains paused; future spokes adopt tested committed Base pins.

## October 8 - cached anatomy-follow candidate; native checks pending

The user requested that the pouch move with the existing anatomy physics.
Base SurfaceFollower and the Wolverine adapter now skin a cached successful
wrap from current circular-section/testicle frames every visible frame, with
current whole-triangle certificates and bounded local contact projection.
Walking rebuilds on invalidation/contact failure; there is no separate cloth
solver, lag filter or cadence reduction. Old interior cloth donor work is
skipped while cached bindings are active. Fixed trim, 32x24 topology and native
materials are unchanged. Shared design: Base docs/MERIDIAN-FOLLOW.md; adapter:
Wolverine docs/NATIVE-CLOTH-FOLLOW.md. Witcher remains paused.

Built developer candidate: 7b6cdd573739ea6482b728401cf5c253fab9bdfd7031e3cd0ff9fab9390997df.
Private build/receipts: Base build/follow-20261008/candidate6 and verification.json.
Source16affd49/Base99ff741 pins plus explicitly hashed named dirty overlays;
unrelated dirty work excluded. No commit, push or normal-release pin change.
Shared follow/runtime/clearance/continuity tests and17 Python tests passed.
Synthetic91-pose small-motion replay: mean5.16613 ->1.65484ms, p95=2.1413ms;
957follow/44walk calls including warmup, zero outer failures. Its max38.6778ms
includes a37.2544ms trim/normals outlier; do not claim a hitch/FPS pass.
The discontinuous16-pose replay costs6.47156 ->7.15208ms with21fallbacks
including warmup and zero outer failures. CPU replay omits skinning/GPU/UI
invalidation and synthetic inputs are not captured intermediate native motion.

Human prototype PID19380 remains open on prior25dc0842 runtime. Its DLL and
normal retail4f4900a5 remain unchanged. Initial sealed candidate launch exited0
before creating a graphics device/gameplay while the human copy was open;
this is NOT a native pass and its cause is not confirmed. The final-candidate
attempt at lighting-20261008/room/runs/20261008-192920-d04f08 also exited0
before graphics/gameplay. Both owned children exited; the human game is intact.
The final candidate is staged only in the stopped owned sealed test room.
The user was asked to close the running prototype to unblock native checks;
no reply yet. Do not kill it or overwrite its DLL. Do not infer native success
from the build, synthetic CPU replay, or exit0 at startup.

Next: with the human copy closed, run the final candidate in the grey room,
complete Test-MeridianCandidate18 cases, inspect front/side/oblique naked and
clothed attachment plus walk/jump/stop, record follow/rebuild/fallback and frame
costs, then update only the developer prototype with matching native evidence
and exact rollback/settings verification. Full coupled controls, body resources,
LODs and campaign remain unverified; attachment gate is NOT passed.

## October 8 - installed local walking and whole-garment material follow-up

The user confirmed that white/grey switching affects the whole jockstrap.
Installed developer runtime: 25dc08422d5bc6585d704ccd937a648356d3d0e10b134ba59bd94dbaff6786f9,
only in %LOCALAPPDATA%/MaleMod/MeridianPrototype. The prior 29ebe88c runtime,
manifests and native evidence are preserved in rollback-performance-20261008-183418.
Rollback validation passed; current WolverineLive.ini and TeachingFluid.ini
hashes are unchanged. Normal retail runtime remains 4f4900a5. No commit or push.

Base now refines the two curved testicle solids with 48 virtual longitudinal
intervals and curvature-weighted resampling of the existing surface rows.
The fixed 32 rays, 24 render rows, 2471 vertices and 4816 triangles are unchanged.
No proxy rendering or cadence reduction. Exact 16-pose six-repeat CPU replay:
mean total 5.63073 -> 5.78195 ms; same fallback counts, no outer failures.
This is post-skinning CPU timing, not game FPS. A new SDK-free sub-row curved
obstacle regression passes and fails against the previous installed header.
Existing clearance, seam, continuity and runtime tests plus 17 Python guide/
surface tests passed. Base import/provenance verification passed.

Wolverine owns explicit U/V/W clamp, zero mip limit/bias, fixed filters and
linear sampler state, visible-face normal handling, and native inverse scene
depth in gameplay alpha. The measured gameplay vertex/pixel disassembly confirms
the clip-w inverse-depth contract. This supersedes the earlier gameplay-opacity
exception. These fixes cover the waistband and straps as well as the pouch.
They identify material-contract defects, not a proven cause for every reported
flicker. Native diffuse shading still changes with pose/light; human-play
confirmation of the complete flicker repair remains pending.

Final native run 20261008-182045-e3cc25 completed all 18 size/width/angle/state/
naked cases with zero reported draw rejections and exit0. Front, side, actual
front/rear oblique and walk/jump/stop captures were reviewed. Last cumulative
sample: 1921 attempts, 1838 wraps, 83 transported, 82 uncertified; Draw mean
5.9645 ms, max27.451 ms. The earlier five-case sweep stopped on a missing queued
capture log despite a completed native capture; the writer now accepts the
completion receipt. The complete rerun is the sampled evidence.

Tank diagnostic run 20261008-183018-8df021 audited 7921 material passes with zero
state mismatches. Its private FOV130 inspection preset was restored byte-exactly
to FOV90 afterward. Face maps remain aligned. Title overlays obscure the pouch,
so these captures do NOT establish tank cloth visual acceptance. This also
clarifies the earlier 29ebe88c note: its cited title images showed face/body,
not a clear unobstructed pouch inspection. All owned runs exited0; no host
keyboard/mouse/focus or human-play process was driven.

The full attachment gate remains incomplete: extreme fit/faceting, uncertified
transported contact, all coupled controls, body resources/LODs and campaign
transitions remain unverified. No accepted runtime promotion. Source, offline,
native and human verification are separate. Witcher remains paused; future
spokes must consume a tested committed Base pin and measured binding revision5.

Private build/evidence/install receipts:
Base build/fidelity-20261008/{candidate2,native-evidence.json,install-receipt.json}.
Shared implementation: Base docs/MERIDIAN-CURVATURE.md.
Adapter implementation: Wolverine docs/NATIVE-CLOTH-FIDELITY.md.

## October 8 - installed native lighting repair, developer prototype

User requested continuation of gameplay lighting flashes, black tank cloth,
misplaced face/hair textures and excessive white-material bloom. The installed
prototype is now 29ebe88c81e10fd95a26f81ec0e1c9950ab1dd1ae0fe84f0a4ce977b73e4a6c7,
only in %LOCALAPPDATA%/MaleMod/MeridianPrototype. The missing Wolverine Jockstrap
Prototype desktop shortcut was recreated against the canonical Play script.
WolverineLive.ini and TeachingFluid.ini were preserved by exact SHA256. Previous
01446089 build and manifests are retained in rollback-performance-20261008-174541;
Restore-PreviousPrototype.ps1 -ValidateOnly passed. Retail remains 4f4900a5.

The Wolverine adapter now captures coherent current-pass ambient/SH/directional/
point/spot lighting, caches pixel shaders by native light capabilities, and skins,
wraps and uploads garment geometry once per render frame across lighting passes.
Tank additive passes preserve scene-depth alpha; tank opaque cloth and fluid use
native inverse depth with smooth HDR highlight shoulders. Default-pool skin maps
fix a reproduced sealed D3D9Ex loading failure that left native textures mapped
onto replacement UVs. All four maps have existing reset/reload handlers. The
32 rays, 24 rows, fixed straps, shared geometry and anatomy cadence are unchanged.

Final diagnostics-disabled native run 20261008-173708-c20829 completed 18 cases
with zero reported draw rejections and exited 0. Front, side, actual camera-orbit
oblique, and jump/stop captures were reviewed. Last cumulative garment sample:
721 attempts, 673 wraps, 48 transported, 43 uncertified; mean Draw 5.3736 ms.
This is CPU submission timing, not game FPS. Separate traces audited 1,201
room and 3,241 tank passes with zero state mismatches. Tank captures show aligned
face maps and blue-lit cloth without the former black/white-glare extremes.
The clinical timeline submitted 254 fluid updates/draws without reported draw
failure, but overlay/glass obscured the stream: fluid-bloom visual acceptance is
still pending. Deposited-fluid shaders retain their previous response.

Full attachment gate remains incomplete. Transient incomplete pouch coverage
after control changes, extreme fit, uncertified contact, campaign traversal,
all body resources/LODs and complete control combinations remain unresolved.
Human play of this exact revision is pending. Neither the flat probe nor shader
variants prove the cause of every missing-coverage capture; do not claim that.
One final shutdown capture was truncated and excluded from reviewed evidence.
All private runs ended; host input/focus were never driven. No commit or push.

Private exact build, native receipt and install receipt: Base
build/lighting-20261008/{probe,native-evidence.json,install-receipt.json}.
Implementation and investigation: Wolverine docs/NATIVE-MATERIAL-REPAIR.md.
These graphics contracts belong in the spoke. Other ports should reuse Base's
fabric/geometry and implement their engine's current light/depth/HDR lifecycle;
never copy Wolverine registers or tank headroom values into shared headers.

## October 8 - installed full-rate performance update, 32 rays

The user explicitly requested implementation, then corrected the ray count to
32, and authorized continuation after a Windows restart. Current developer
prototype DLL: 01446089bdede19b0d01d925ffccd385f9e8ddab65d9909e6446308b84689f42.
It is installed only in %LOCALAPPDATA%/MaleMod/MeridianPrototype. The existing
Wolverine Jockstrap Prototype shortcut launches it. Current settings, including
Overall 95 / Length 100 / state 0, were preserved by exact hash. The previous
9e42b4d4 build and manifests are backed up under
rollback-performance-20261008-153721, with a verified Restore-PreviousPrototype.ps1.
Retail and the accepted human sandbox were not promoted or modified.

Four shared caches/reuse changes preserve exact 80-ray output and reduce the
paired post-skinning CPU replay mean from 14.9348 to 12.4194 ms (16.8 percent);
fallback time falls from 30.0996 to 20.7264 ms (31.1 percent). The separately
requested 32-ray recipe retains 24 rows and cuts pouch triangles 3760 to 1504.
Update rate, 240 Hz anatomy integration, 24 constraint iterations, materials and fixed
straps remain unchanged. This is not a game FPS claim.

The final resumed native run completed all 18 sampled cases with zero reported
draw rejections, plus saved-user-controls and front/side/oblique attachment and
movement inspection, and exited with code 0. Last cumulative sample: 601
attempts/draws, 439 wraps, 161 transported, 161 uncertified, mean garment Draw
5.3001 ms. Full attachment acceptance remains incomplete; extreme cloth shape,
uncertified contact, campaign transitions and complete body-resource/LOD coverage
remain limitations. Human play of this exact build is not yet observed.

The first 32-ray sweep coincided with Windows MEMORY_MANAGEMENT 0x1A/0x41792 and
stopped after 16 captured cases. Cause is unresolved. Preserve this incident;
do not infer that successful continuation proves a driver, RAM or mod diagnosis.
The user explicitly requested continuation; the resumed test used the same DLL,
with diagnostic raw capture disabled. No driver or OS setting was changed.

See Base docs/PERFORMANCE-IMPLEMENTATION.md for algorithms, evidence, shared
adoption and reproduction. Exact build and private native receipt are under
Base build/performance-20261008/candidate32 and native-evidence.json. Source and
verification-tool changes remain local, uncommitted and unpushed. Wolverine is
16 commits ahead of origin/main, with pre-existing dirty work preserved.

## October 8 - full-quality performance direction

The user explicitly rejects a 30 Hz cloth-solve compromise and requests a
holistic high/low-level audit. Preserve full-rate motion, appearance, contacts
and current solver fidelity. Start with Base's docs/PERFORMANCE-ARCHITECTURE.md.
It supersedes the earlier lower-cadence and lower-resolution priorities.
The installed prototype remains unchanged. Its actual human-play log exposes
9,964 transported fallbacks in 11,041 attempts, garment Draw mean 23.6496 ms,
and substantial anatomy physics/surface cost. Earlier successful-pose replay
alone is not representative. Existing SIMD and four-worker geometry scheduling
are already present. Priorities are solver feasibility/state reuse, removing
redundant exact work, short engine-buffer ownership, and dependency-aware
parallelism. An isolated exact-output distance-reuse experiment reduced CPU
clearance roughly 9-10 percent across paired runs; this is not an in-game gain
or an installed numerical change. See the audit for evidence and all limits.

## October 8 - posterior trapping, garment continuity, and even room lighting

The user tested the October 7 developer prototype and reported persistent
posterior shaft trapping and frequent garment disappearance during movement.
They also requested more even lighting in the grey room.

The shared anterior-envelope query now represents the connected tissue between
the two independently colliding lobes. Its bounded, nonimpulsive correction and
mass-weighted relative-velocity projection preserve tangential swing. The native
adapter suppresses an opposing posterior contact only where this anterior web
owns that contact, and includes the previously omitted terminal rod segment.
Existing bend, spring, gravity, damping, and animation parameters are unchanged.
The opt-in candidate consumes the new Base header. An older pinned Base keeps
its original path; this must be explicitly adopted and pinned before a normal
release. The immutable reference snapshot was not edited.

The pouch now retains a valid material surface in a body-boundary frame and
transports it with current hem and rig controls when the meridian optimizer
fails. It attempts bounded current-pose contact repair instead of skipping the
draw. Initial frames use the authored skinned cloth until a valid surface exists.
Contact-certificate failures are counted separately: continuous visibility is
NOT proof of perfect cloth collision, self-intersection freedom, or skin coverage.

Native candidate fix4 recorded 1,561 draws for 1,561 evaluated garment attempts,
including 127 transported poses; 115 fallback poses lacked a complete collision
certificate. Its 18-case size/width/angle/state/naked capture sweep had zero
reported draw rejections. Combined maximum size still produces poor cloth shape.
The command writer hit a Windows replacement sharing race during cleanup; it
now uses atomic File.Replace with bounded retry, and cleanup was completed.
This is a test-control change, not a gameplay input override.

The SDK-free recovery fixture reproduces a shaft remaining behind the lobes
without the anterior guard, and validates recovery plus a separate sustained
motion-forcing case. The tracked Wolverine recipe is
tools/iteration/verify_anterior_recovery.py. Its output explicitly separates
numerical proof from native/visual acceptance.

The final lighting recipe is --studio --even-lighting: upper/lower sky fill .85,
a weak .035 directional key and four shadowless .10 azimuth fills. Native front
and rear inspection showed much more even illumination; the intermediate sky-
only variant still left the back too dark and was not selected. The ordinary
studio recipe still regenerates its original exact SHA256. The new layer's
SHA256 is 10adb25651b10b14db1ee490feeb17b0ae300ed558c2b507d16f9c2a5789d5eb.
Each prototype gets its own mutable layer; shared assets are immutable hard
links on E:, reached through a private CookedPC junction. The accepted room's
package is not overwritten.

Final candidate: build/bugs-20261008/fix5, runtime SHA256
9e42b4d47c36b972945c4f991e3708cfee78638d75633f0bf6eb6ff1fe98e5a5.
It exports Wolverine 16affd49da5a122df776969574ca62a984b59425 and Base
99ff741ea95f18ed84526c35a6c3f38a37d857b6, with explicitly hashed current
Base/adapter overlays. Unrelated dirty worker changes remain excluded.
Final exact-build verification completed: all 18 native cases captured with zero
reported draw rejections; walking/jumping/stopping and default appearance were
reviewed. Last cumulative sample: 1,921 evaluated attempts and 1,921 draws,
88 transported poses, 76 without a complete collision certificate. Draw mean
14.72 ms, maximum 56.89 ms in the sealed room; this is not a campaign FPS claim.
The final SDK-free fixture reproduced posterior trapping with the guard disabled
and passed enabled recovery and independent motion-forcing tests. The enabled
recovery ends 7.39 units anterior with .185 units of lobe drift.

The Desktop Wolverine Jockstrap Prototype now selects fix5 and even-v3.
Its settings hash is unchanged; exact prior runtime, stage, manifest and a
validated rollback script are retained in MeridianPrototype/rollback-20261008.
Launch-contract validation passed. Human play of this new revision has not
been observed. The prior user-play report belongs to candidate p.

Attachment status remains incomplete: default native naked/front views and
the candidate matrix are evidence, but not a pass for every coupled control,
body resource/LOD, moving front/side/oblique view or campaign transition.
No regular retail/accepted-human runtime promotion, Git commit, push, or release.
Witcher remains paused. Shared numerical/continuity modules are ready for its
future pinned adapter adoption; no Witcher gameplay claim is made.

## October 7 - textured developer-play checkpoint; NOT accepted

The user requested in-game play, soft ribbed white pouch fabric and one thin red
and one thin blue waistband stripe. Selected developer candidate: native-build-p,
runtime SHA-256 a83dcb200e44b7313550b7ce89fdc693a90072891fa3ac3f733c77f9ef8627a4.
Source headers were restored to that exact tested candidate after rejecting
later experiments. The accepted retail/human runtimes remain unchanged.

A separate human-play prototype is prepared and was launched at
%LOCALAPPDATA%/MaleMod/MeridianPrototype. Wolverine's
tools/iteration/Play-MeridianPrototype.ps1 verifies its exact runtime, executable,
authored floor and private checkpoint. It uses physical input without the agent
input shim, timer or automatic pause. It does not change the guarded accepted
Play-NativeSandbox.ps1. Start at Overall/Width/Angle 50. This is developer review,
NOT a passed attachment gate. Human interaction must be recorded separately.

Native evidence: 18 cases captured at 1920x1440 in
live-room/runs/20261007-183518-437274/material-p. Three cases contain reported
rejection lines: combined-max, return-default and mechanical-2. Logging is
throttled; this is not a failure-frame count. The default frontal appearance was
inspected: white pouch/trim with thin continuous red and blue stripes.
Combined-max is visually REJECTED: jagged/distorted cloth even when some frames
satisfy proxy separation. Full motion, LOD and campaign checks are NOT accepted.

Base owns shared wrapping, analytical proxy supports, whole-triangle separation
and meridian_material.hpp fabric intent. Wolverine owns the observed two-layer,
seven-row waistband mapping, native buffers and meridian_material.h. Its
derivative-filtered rib shader uses reflected LightDirection, LightColor and
AmbientColorAndSkyFactor, plus seven WorldIncidentLighting vectors and the two
native SH basis cube samplers. SH evaluation follows measured native shader
disassembly. This implements scene directional/SH diffuse lighting, not full
spotlight/shadow parity. Close-up weave review remains incomplete.

Skinning now interpolates individually skinned donors plus transported offsets;
the prior method introduced cross-donor terms by skinning an interpolated point.
Current HDR palettes, per-section actor/view matrices and matching targets are
required; all donor points are converted into anatomy actor space before fitting.
There are 3623 draw vertices, 7072 triangles, 1801 native skin samples; cloth alone
has 1921 vertices/3760 triangles. Collision guides are numerical only. No overall
frame-rate improvement is established. Runtime adaptive origins are still pending.

Later q/r repairs attempted cap-directed seam fitting, repeated convex resampling
and preserved contact knots. They exposed nonconvergence, costly iterations and
invalid extreme output. Projection and oval-loft trials did not justify replacing
p. These experiments remain only in ignored build output. Do not call them fixes.
Complete actual-skin containment by the proxies must be checked; proxy separation
alone is insufficient. Strict geodesics, full self-intersection and the mandatory
attachment gate remain unproven. Witcher adoption requires a tested pinned Base
revision and its own measured bindings/material adapter; no Witcher install.

## October 7 - live meridian wrapping candidate, not an accepted installation

The current request is to make the jockstrap work in Wolverine. The previous
native donor-only mesh was insufficient: it did not rewrap or check collision,
and independent interior skin donors produced conflicting deformations. Its
previous screenshots are not acceptance evidence for this new implementation.

Base owns the new shared code in `meridian_clearance.hpp` and `meridian_rig.hpp` beside
`meridian_runtime.hpp`. Wolverine's `meridian_adapter.h` supplies actual body
and anatomy bindings, current bone palettes, and the existing CPCenter/CPRadii/
cpBasis physics values. Interior cloth is now rebuilt from the current rig and
sewn outline, not independently skinned to nearby anatomy triangles. Seven
perfect circular sections share six tapered links and an aligned rounded dome.
The two 3-percent-expanded tapered ovoids use the current physics center, axes
and radii. A common native skin mapping per ovoid preserves concentricity.

The runtime fits the sewn outline against both point and complete-edge contact,
applies the same bounded displacement to its hem/nearby trim, repairs small
longitude-order reversals, constructs outward meridian envelopes, and certifies
every cloth triangle against every convex support solid. Analytical support
functions replace scans of tessellated collision objects. Near attachment and
tip, correction can move axially within the same longitude plane; radial-only
correction incorrectly rejected valid cap-adjacent paths. The cloth terminal
point may advance for thickness/clearance; the blue dome's apex is unchanged.
The strict global geodesic and universal convex-turn claims are NOT established.

Geometry/binding contract revision 5: 80 columns, 24 rows, 1,921 welded cloth
vertices and 3,760 cloth triangles. Twenty-four render-only UV seam aliases share
positions and summed normals with the welded grid. Total draw: 3,623 vertices,
7,072 triangles, one opaque pass. Only 1,801 samples need native skinning;
collision tessellation is reconstructed numerically and never rendered.
Covered anatomy is hidden only after THIS FRAME's cloth draw succeeds. Failed
buffer locks release the incomplete buffer. Failed numerical poses retain the
full anatomy draw instead of claiming a valid garment. The original source
anatomy, collar donors, body resources and numerical mechanics remain intact.

Current native builds and captures are private under
`build/meridian-runtime-20261007`. Build derivatives still export accepted
Wolverine 16affd49 / Base 99ff741e and add individually hashed experimental
headers; unrelated dirty worker/solver changes are excluded. No normal retail
or accepted human sandbox runtime has been replaced. Run the shared
`profiles/meridian-regression.json` through Wolverine's repository-owned
`Test-MeridianCandidate.ps1`; it records requested controls, native captures,
reported numerical errors and explicit unreviewed visual status. Optional
RenderWidth/RenderHeight on Open-NativeSandbox allow higher-resolution native
captures without touching host input or focus.

The full attachment gate, campaign, supported LOD matrix, runtime adaptive
origin redistribution and blanket self-intersection acceptance remain pending.
Do not promote this candidate merely because compilation or support-plane tests
pass. Source/offline/native/visual evidence are separate. See
`docs/MERIDIAN-RUNTIME.md` for the latest measured run and limitations.

## October 7 - meridian surface engine performance prototype

The user's current request is native performance iteration, including lower
cloth resolution and omitting hidden anatomy/inspection guides. Shared Base
meshing now supports cosine-spaced rows clustered at BOTH seam and rounded tip.
Uniform coarse grids either failed pinned-seam clearance or ballooned locally;
40 angular columns cut the attachment boundary and were rejected. The selected
80-column / 24-row cloth has 1,921 vertices and 3,760 triangles (85.2% fewer
cloth triangles). All static triangles clear the original nine blue proxies.
Only the new hem ribbons are reduced to 33 rows. Original waistband/glute
geometry is retained. Cloth plus all fixed trim: 3,599 vertices / 7,072 triangles.

Base `include/malemod/garments/meridian_runtime.hpp` provides SDK-free source
triangle donor transport with rotating offsets and rebuilt mesh normals.
Wolverine owns donor IDs, bone palettes, source extraction and Direct3D buffers.
The private native candidate uses one opaque pass, a reusable dynamic VB with
DISCARD, a static IB, and no blue guide draw. It suppresses 31,998 classified
anatomy triangles only after cloth drawing succeeds, retaining 3,002 collar/
noncovered triangles. It preserves full numerical anatomy, seam donors and
pressure support. It bypasses the retired garment worker/solver entirely.

Observed in an isolated native grey-room copy: cloth drawing, acknowledged
Overall 1 / 50 / 100 changes, camera orbit, walking, and return to default50.
Twenty-one Python geometry tests and the standalone Win32 C++ transport test
pass. Actual 2,000-update optimized Win32 CPU benchmark: mean .557 ms,
p95 .673 ms, max 1.280 ms. Native cumulative update mean reached 1.536 ms
(max 2.363), draw/pose/upload/submission mean .812 ms (max 1.220). These are
inclusive CPU measurements, not GPU timings or an FPS gain. Native complete
frame samples remained roughly 70-73 ms; the existing full anatomy surface/
physics pipeline remains the main cost. There is no controlled before/after
FPS claim. No normal retail or human sandbox runtime changed.

This is donor-driven kinematic cloth, not a new dynamic cloth solver. The
adaptive ray distribution and collision certificate are authored offline.
Live path redistribution, dynamic whole-surface collision/self-contact and
fresh rewrapping after morphology changes remain unresolved. Wide native views
are partial visual evidence, not the full attachment gate: Width combinations,
all mechanical states, extreme rest angles, close front/side/oblique collar
views, body-resource/LOD coverage and campaign transitions remain untested.
The candidate is explicitly unaccepted; retain the previously accepted runtime.

Native tested candidate SHA256:
B09DF57440807E1161EAFE5E10BD9C5047C41B7FC7D3065D87CD50CDBAE31556
Base output: `build/meridian-runtime-20261007/` (private generated assets/evidence).
The explicit private overlay uses accepted Wolverine16affd49/Base99ff741e
plus individually hashed new shared header, adapter and recipe. Other dirty
cloth work is excluded. Native child ended at the configured 300-second limit
(status124); owned audio restoration returned HRESULT0 and the child is absent.
No host keyboard, focus or audio settings were changed. Normal runtime hashes
were rechecked unchanged. There is no release or commit in this iteration.

Adoption: author/validate a versioned geometry+donor recipe, commit/pin the
shared Base revision when requested, bridge it through each adapter, and pass
its full native attachment/motion/campaign gate before normal installation.
Witcher remains unchanged; it must supply its own measured donors and export/
renderer bridge rather than copy Wolverine buffer layouts or source IDs.

## October 7 - white surface from adaptive meridians

The user requested using the existing rays as the new white cloth surface.
Base owns `malemod_base/meridian_surface.py`: cyclic neighboring meridians
form narrow panels, resampled by arclength and interpolated by polar radius
and height. This accommodates the small axial backtrack at the rounded tip.
The 40 adaptive origins remain construction guides; four angular subdivisions
and 80 lengthwise rows create the surface. Its single open boundary follows
the complete attachment outline. One cloth apex closes the distal end, offset
.18 uncalibrated source units from the collision apex to allow cloth thickness.

Every complete triangle must lie outside each convex collision proxy on at
least one proxy support plane. This is a conservative whole-face certificate,
not merely a vertex/centroid sampling check. Corrective projections are static
reference meshing, not fabric dynamics. No retired pouch solver is restored.
The Wolverine offline adapter exports `white-cloth.obj` with UV seam aliases
and `white-cloth-inspection.png`; the original blue/ray inspection is retained.
Output: Base `build/collision-chain-white-cloth-20261007/`.

No game installation or runtime has changed. Native attachment integrity,
motion, morphology/LOD and campaign acceptance remain untested. Shared meshing
is in Base; measured inputs/rendering remain in Wolverine. Future spokes adopt
through a tested pinned Base revision, not copied independently maintained code.

## October 7 glans dome - current collision shape

The user requested deleting the last tip circle and making its former center
the apex of a hemisphere-style dome whose base is the previous crown circle.
The shared dome keeps that rim bit-identical and the existing tip center exact.
Base radius and apex height differ (3.63628 and 4.53223 source units), so preserving
both requires an axially scaled hemisphere / half-ellipsoid, rather than a
mathematically exact sphere. This distinction is explicit, not a fitted tip
movement. The active collision geometry is six tapered links, seven circles,
one closed rounded dome and two physics concentric ovaloids. The last tapered
link and tip circle are removed from rendering, collision queries and OBJ.
Forty ordered adaptive meridians now end at the actual dome apex. Smooth fixed
hem straps are retained. Output schema is 2, with only seven active radii/normals
and eight centers (the eighth center is an apex, not another circular section).
Current output: Base `build/collision-chain-dome-20261007/`.
Seventeen numerical geometry tests pass, including exact shared rim/apex,
closed nondegenerate dome topology, and the equal-height/radius hemisphere case.
The adapter checks actual distal glans vertices against the tessellated dome.
Native attachment, movement, morphology/LOD and campaign gates are untested;
no game runtime installation changed. Shared dome math is in Base and game
source sampling remains in the Wolverine adapter, for future pinned spoke adoption.

## October 7 smooth fixed hem straps - current iteration

The user requested smoothing the jagged orange hems and adding a thin fixed
strap along each, joining waistband to the under-straps. Base now fits one
continuous cubic per hem with exact endpoint preservation, bounded control
handles and measured convex-proxy clearance constraints. The early single-axis
lift fit stretched unacceptably far and was rejected; bounded multi-axis fitting
keeps the guide near its source path. The final two curves have .20 source-unit
proxy clearance and carry closed fixed ribbons .30 wide and .04 thick. These
are uncalibrated measured source units, not claimed SI dimensions. No cloth
solver or pouch surface is initialized.
The adapter retains waistband and existing straps, adds two narrow hem ribbons,
recomputes the forty adaptive meridians from the smooth attachment outline, and
exports `fixed-straps.obj` alongside collision/ray geometry. Current output:
Base `build/collision-chain-fixed-hems-20261007/`.
Fifteen numerical geometry tests pass. Source anatomy and enlarged tip collider
are unchanged. Native attachment integrity, animated fixed-strap transport and
campaign gates remain untested; no runtime or installed game changed.
Shared functions live in `malemod_base/surface_guides.py`; Wolverine owns measured
source input/render export. Other spokes adopt through their pinned Base adapter.

## October 7 ordered meridians with dynamic bend density - current direction

The user clarified longitude-like meridians: maintain cyclic order, converge
at one pole, and do not intersect before that endpoint. The fixed-lateral lane
interpretation is superseded. Each ray now stays in a distinct outward longitude
half-plane around a shared polar axis; positive radial support keeps rays off
the axis until the pole. Local angular-order reversals in the attachment guide
are repaired without reindexing neighbors, with collider clearance applied only
outward in the repaired longitude.

The user then requested dynamic redistribution toward more dramatic wrapping
curves (including testicles), away from straight spans. Base evaluates 160
candidate wraps, scores total turn, maximum turn and path detour, smooths density
cyclically with a coverage floor, and places forty origins by density quantiles.
All weights and origin positions recompute from the supplied geometry on every
call. Coincident proxy-section vertices are removed before measuring bends.
This is an offline geometry algorithm, not an installed live game feature.
The Wolverine adapter supplies measured geometry and pole/axis, calls shared
Base `adaptive_meridian_paths`, and renders/exports the same forty guides.
Current output: Base `build/collision-chain-adaptive-meridians-20261007/`.
Thirteen numerical geometry tests pass, including geometry-driven redistribution,
ordered meridian half-planes and a common pole. Native attachment, animated
wrapping and campaign gates remain untested; no game installation changed.

## October 7 parallel lanes - latest ray correction

The user rejected crossings and asked that the rays remain parallel in the
side-to-side axis. The adapter interprets this as the observed lateral axis
(source -Y; horizontal in the front view). Each of the forty anchors now has a
fixed lateral coordinate and wraps in its own parallel sagittal plane. Distinct
lanes cannot cross in 3D. They terminate at separate points in a row at glans tip
height, retaining the outline's full starting width; a single convergent tip
point is incompatible with zero lateral movement. Some row endpoints therefore
lie outside the glans width. This is explicit conceptual guide geometry.
The enlarged tip collider is unchanged. Shared lane routing is in Base
`malemod_base/taut_guides.py`, not an adapter fork. Nine geometry tests pass.
Current output: Base `build/collision-chain-parallel-inspection-20261007/`.
Earlier radial/convergent previews are superseded. Native attachment/motion and
campaign checks remain untested, no installation or cloth simulation performed.

## October 7 enlarged tip and forty taut inspection paths

The user requested widening and slightly advancing the final glans circle to
fully enclose the distal wireframe glans, then forty taut rays from the ENTIRE
orange outline (arc and both hem guides) to the glans tip. Base owns measured
frustum enclosure, per-plane collision sections, visibility graph routing and
convex-turn constraints. The Wolverine adapter selects source geometry/axes.
Tip enclosure covers all measured vertices distal to the crown, including the
inscribed polygon margin; the cap advances 0.174101 uncalibrated source units.
Forty paths are shortest polygonal collision-free paths with consistent turn
sign in their selected radial plane. They are not globally shortest 3D geodesics.
Some existing body hem points were embedded in the flared root proxy. Those
portions are lifted outward to its surface (maximum 1.25126 source units);
the rest of the body guide and the strap junction stay intact. The private JSON
records original body guides, lifted guides, exact ray anchors and receipts.
Current output: Base `build/collision-chain-taut-inspection-20261007/`.
This remains an offline inspection with no cloth simulation or game installation.
Native attachment/motion/campaign gates remain untested.

## October 7 strap convergence and conceptual hem revision

The user directed both glute strap ends to meet just behind the testicles,
conforming to the inner thighs, and two orange conceptual hems from the ends
of the 80-degree bottom waistband arc to that shared junction. This remains
static inspection geometry with no cloth simulation. The Wolverine adapter
accepts `--body-input` for the saved measured body; Base owns closest-triangle
projection and guide curves in `malemod_base/surface_guides.py`.
Output: Base `build/collision-chain-hem-inspection-20261007/collision-inspection.png`.
Native attachment/motion/campaign gates remain untested; no installation.

## October 7 latest direction: collision inspection only

The user discarded the white pouch and its fabric logic, retaining fixed waistband
and straps. Do not resume pouch construction independently. Base now supplies
8 circular sections / 7 tapered closed links, 2 concentric physics ovaloids and
an 80-degree bottom waistband arc. The Wolverine offline adapter is
`tools/render_collision_chain.py` (pass `--base <Base-checkout>`).
Private render: Base `build/collision-chain-inspection-20261007/collision-inspection.png`.
Three shared geometry tests pass. The image uses matching historical anatomy and
mechanics with separately captured fixed trim; it is not a native gameplay image.
No Base runtime pin, game installation or installed runtime changed. Native motion,
attachment matrix and campaign checks remain untested. See Base
`docs/COLLISION-INSPECTION.md`. Earlier pouch records below are historical.

## October 7 supported-trim owned-room candidate

Wolverine source 428e3cf adopts Base 85f9b60 via the pinned dependency.
The worker accepts an explicit shared parameter set; generic callers retain
existing defaults. Wolverine opts into fitted rear straps/upper band and a
persistent 12x24 front cloth sheet. Lower-front band retains necessary flex.
Saved live-pose Base replay passes 180 updates of contact and material checks;
strap/root/waist/collar unit gates and source provenance pass.
This source snapshot is for isolated native verification. It is NOT installed
in the human room or retail game and is not a release. Native movement, size
changes, feedback/cadence and complete attachment matrix remain unverified.
Rollback stays build/playable-cloth-20261006-a/previous-owned-d3d9.dll (02A654...).

## October 7 glute crease route correction - development only

Base fb7f5ff removes the extra downward steering offset from measured glute and
medial strap targets. Regenerated native donor routes keep the forward hip
origin, cup higher beneath the glutes and retain both complete body resources.
No waist/root/anatomy donors or native draw indices changed. Captured native
pose replay passes preparation and 12 stationary contact/material steps; rear
and side offline full-mesh renders reviewed. Native motion, all-size fitting
and full attachment visual matrix remain pending. Physics performance remains
unacceptable (105-142ms per step); this is not a playable release or human install.
Accepted retail/human runtimes and exact rollback remain authoritative.
## October 7 shared contact repair - isolated candidate only

Base4256c94 covers contact search application guards, final-pose settling and
extension/sewing checks after contact. Exact new native-pose replay passes
preparation and12stationary steps; startup29seconds, physics86-113ms per step.
This is not realtime acceptance. Direct live-fit/cap experiments failed and
remain ignored. Complete measured body resources now supersede the legacy
inflated thigh proxies in deferred garment conversion; anatomy physics is
unchanged. Native visibility/motion and the complete attachment visual matrix
remain pending. Accepted human/retail hashes and exact rollback are unchanged.

## October 6 verification closeout

Owned candidate F runtime ED71B58A0F93040EC64301D2010F8BFD0703A748566A1EADD9F67065085021C2
was closed and rolled back with exact saved settings. Owned/human sandbox DLL:
02A654BA91B7AAC7BE3A8E9EF958EF61B178210A028BB50224EFC626AD693FDE.
Retail DLL remains:
4F4900A5E70CE9BB127B46C3D7FE57EF74FFEACE8A5AE704D3DA1EFF6E2BA9A3.
No owned Wolverine child remains. No host input/focus or audio settings changed.

Worker cumulative-time/reaction tests and actual hidden HAL rendering tests pass
on the clock/scene-ownership source changes. The clock fix is not yet verified
in native gameplay. Source commits are local; nothing is released as playable.
Base pin a917c55801db89e87237c80ba1ff788952406d54 preserves numerical code and
normalizes garment source hashes to LF for reproducible checkout verification.
Startup equilibrium, real-time cloth cost, native visibility/motion, existing
strap-route fit and the full attachment visual matrix remain open blockers.

## October 6 persistent garment remaining blockers

The adapter captures each body resource and anatomy from the HDR scene target,
keeps anatomy view/local matrices independently, rejects mixed-target poses,
and retries the cloth draw after body/origin observations. Offscreen production
HAL tests pass, including target mismatch rejection and poisoned unrelated
matrices. This does not establish a native camera pass.

The native F run failed unpublished dressing equilibrium in the captured startup
pose. It ended at the bounded 300-second timeout (exit124), not a CTD. Candidate E
previously showed the striped garment from the rear, then lost it after orbit.
Both runs are private evidence; no accepted human/retail installation occurred.

A separate confirmed clock bug discarded active time and recreated material
after any render hitch over one second. The clock now retains that active span;
explicit pause/scene/character lifecycle suspension and reset remain authoritative.
Worker tests cover a 2.975-second hitch followed by continuous advancement.

Performance remains unacceptable: saved full-resolution contact/material replay
requires roughly79-108ms per 1/120-second physical step. A nearest-face interior
classification experiment gave no useful gain and remains ignored/unadopted.
Native motion, startup equilibrium, pose strap-route and complete attachment
matrix are still unresolved. Retain the accepted runtime and rollback.

## October 6 persistent dressing native candidate - isolated verification only

Base5ac1639 pins corrected skin-normal waistband anchors, free elastic rows,
finite-thickness clearance, unpublished reference-to-live dressing, conservative
point-query neighborhoods and ordered contact indexing. Saved native-pose replay
passes contact/material; cache output is byte-identical across 12 frames.
CPU 79-108 ms per 1/120-second step is still too slow for acceptance.
Adapter now calls InitializeDraped only in gameplay; unused nonfinite palette
slots are allowed while every actually used bone remains checked. Invalid
contact/material output is never rendered or applied as anatomical feedback.
Title remote closure is unresolved and gameplay-only dressing defers that path.
No human/retail install and no complete attachment or motion gate claim.

## October 6 reference-pose garment candidate - uninstalled

Base674f89 adds SDK-free reference-pose physical material placement and bent
root edge classification. The worker initializes only on first use/reset or
explicit morphology revision; animated requests retain state. Adapter supplies
identity source palettes and observed native placement. Grey-floor origin is
limited to exact checked-in recipe package hashes. Gameplay cloth now receives
world poses; retail origins remain unchanged. New clean native test pending.
No complete attachment gate, no human/retail installation or release.

## October 6 native root classification correction

Candidate A reached gameplay but rejected cloth initialization: an animated fine
root was off its coarse straight edge. Base 3511c34 uses the authored final
unified seam edge ownership only to close the virtual classification volume.
Wolverine supplies the original ucSeam parent mapping. Actual anatomy positions,
body geometry and physical contact faces remain unchanged.
Worker and HAL render tests pass. The existing native pose strap-route gate
still fails; this remains an open fit issue. Candidate B needs native validation.
Retail and human sandbox are unchanged.

## October 6 playable garment candidate - native verification pending

Development source pins Base f906fe76825e7221bb78f57f95a9900a604826ea.
The shared fit/contact optimization preserves four measured Wolverine size
meshes/layouts byte for byte over five frames. First fit is about 2.3-2.6 s;
dynamic steps remain 40-62 ms and are not real-time acceptance. The worker no
longer interprets valid coalesced active time as a character/material reset.
The producer still excludes pauses, rewinds and explicit engine discontinuities.

Production worker, cumulative reaction/coalesced1.1-second test and actual
offscreen HAL additive-clothing/material/state-restoration gates passed.
This is a development source checkpoint for a sealed native room build, not a
retail install/release. Installed retail and human sandbox remain unchanged at
this checkpoint. Native sustained cloth, collision/self-contact and full collar
visual matrix still need acceptance. Base owns cloth; no spoke fork was created.

## October5 packaging and release checkpoint

The developer grey room recipe is tracked under tools/iteration with
entrypoint dev/sandbox/README.md. Use it by default for native iterations;
it is excluded from uploaded Install/optionalSource archives. The bootstrap
copies stock inputs into an owned clone, rebuilds native layers/dependencies
and generates a fresh local engine checkpoint. No profiles, retail packages,
captures, private audio or compiled sandbox binaries are shipped. Read SANDBOX-REPRODUCTION.md for the fresh clean27-source native startup,
complete-body visual review and human preflight proof. Retained stock bootstrap,
fluid-world origin and later cloth/cadence remain explicit limits.

Beta2 packages the exact approved installed4F4900A5 DLL, source16affd49 and
Base99ff741. Its manifest pins runtime independently from main's development
Base421a786. Exact clean release source rebuilt successfully; packaged observed
binary remains untouched. Fresh install and supported-upgrade fixtures pass
exact rollback, texture backup, settings/customfluid/camera and unsupported
input rejection. Later source cloth/contact/impulse work is a DEVELOPMENT
checkpoint, not deployed by Beta2. See releases/2.0.0-beta.2.md.

Development checkpoint audit: complete dirty native source compiles against
Base421a786. Production worker/reaction transport and hidden offscreen HAL render
and state-restoration gates pass. The native pose test fails its measured strap
origin/medial-return gate after the later route refinement; this failure is
retained, not relabeled as passing cloth acceptance. Shared Base's source cloth
synthetic failures and moving contact/cadence limitations remain documented.
No new production runtime is built into the release from this development tree.

The clean frozen release source also compiles, but the rebuilt binary is not
byte-identical: several PE sections differ. This is compilation evidence only,
not deterministic runtime reproduction. The release retains the independently
verified installed4F49 bytes and their prior recorded source/install provenance.

Historical handoff follows; older release/installed hashes are not current pins.

# Project handoff — 2.0 Beta 1, 2026-09-29

Read [PROJECT-CONTEXT.md](PROJECT-CONTEXT.md) for the durable educational purpose
and the Base hub/spoke architecture before resuming from this runtime checkpoint.

Release target: `gkoogz/XMenOriginsWolverineMaleMod`, tag `v2.0.0-beta.1`, GitHub prerelease. The source snapshot derives from local release commit `65a1983`; the beta metadata commit does not alter the runtime binary. This tag contains the canonical runtime source snapshot rather than a merge into the older repository default branch.

The currently installed and packaged DLL has SHA-256 `FED0695979D6DA9D0C7B21466FF9E1F36009E496687E89A552AA443737C1B71D`. It uses 35,000 anatomy triangles and 32,000 rounded support triangles. Required pressure-field support points and the original coarse motion cage remain; no 61,378-face runtime anatomy fallback remains.

Observed/reproduced: the reduction initially reversed joined-collar lighting normals; remapping now preserves opposite-to-render winding. All 88 packed collar normal sets agree with their posed geometry. A post-movement floppy fixture had 37 crossing triangle pairs on 21 shaft faces before the larger existing contact envelope and zero afterward. Six support-overturn and 18 perched/launch cases pass on the final build.

Installed for user testing: the final contact build was copied to the game's Binaries directory with a verified matching hash and a backup of the preceding DLL. Settings and other assets were untouched. The last fixes have offline regression coverage; user-confirmed elimination of clipping in every game pose is not established.

Open: the user reported a base discoloration artifact, then said “Not working” after the winding repair without clarifying whether it was still discoloration or a load problem. Subsequent requests addressed physics. Do not describe all live shading issues as resolved. Geometry captures are not full game-material validation, and CPU-stage benchmarks are not whole-game FPS.

Distribution: corrected to the complete established release format. It includes verified public 1.9 WBX game patches, unchanged body textures/maps and 22 public default idle clips, plus the current DLL, versioned installer/upgrade/rollback wrappers, manifest, current source and regression tools. It supports supported stock packages and exact approved patched packages without requiring a 1.9 download. It includes no full game packages, private audio, user settings, backups or raw session logs. Generated source/data and offline remapping inputs are versioned; capture banks and some earlier review fixtures remain local-only.

See `releases/2.0.0-beta.1.md`, `releases/2026-09-29-compact-runtime.md`, `tools/remesh/README.md` and `tools/remesh/WORKLOG.md` for build commands, validation details and limitations. The earlier public handoff history remains available under the 1.9 tag.

## Canonical repository synchronization, 2026-09-29

The user's request establishes this checkout as the sole authoritative project: C:/Users/Administrator/Documents/Codex/2026-09-28/hello-https-github-com-gkoogz-xmenoriginswolverinemalemod/work/installed-baseline-20260929. main tracks origin/main. Read AGENTS.md and docs/VERSION-CONTROL.md; the desktop shortcut opens this checkout. Historical sibling work folders are references only.

Runtime source release commit: 65a1983; complete published beta source/packaging commit: f5bdef8. Repository synchronization/instruction commits do not alter the runtime. Built and installed DLL SHA-256 remains FED0695979D6DA9D0C7B21466FF9E1F36009E496687E89A552AA443737C1B71D at C:/Games/X-Men Origins Wolverine/Binaries/d3d9.dll. This sync verified that DLL, all eight installed PNG/DDS textures/maps, and the three installed game-package hashes against manifest.json. Existing fluid/shape/audio preferences remain user-managed and outside Git. No new build, game installation, backup or release upload is performed for this sync; previously installed runtime and rollback backups remain in place.

The previous GitHub main tree was older than 2.0 and had unrelated history. Its ancestry is retained through a merge that keeps the current project tree, without force-pushing main or reintroducing stale runtime files and archived ZIPs. Previous branches/tags remain intact. The existing 2.0 prerelease and assets are not duplicated or retagged.

Local ignored payload/ now contains all 36 manifest-verified released files. A fresh clone can run tools/Get-ReleasePayload.ps1, optionally with -ArchivePath pointing to the existing complete ZIP. This avoids putting duplicate compiled binaries/textures/audio/release archives into new Git commits while retaining complete installer support.

## Compact installation packaging

At the user's request, the install download excludes developer source/authoring fixtures (provided in a separate optional Source ZIP and GitHub) and the redundant natural/erect PNG fallbacks. Full-resolution DDS skin maps and all precomputed mipmaps remain byte-identical, as do the DLL, patches, menu PNG blends, normal/specular maps and public audio. No runtime source, mesh, physics, texture pixels or live installed files were changed. Existing fallback PNGs are preserved on upgrade. Complete clean install, supported upgrade, exact rollback, settings preservation and unsupported-input rejection fixtures passed with the smaller 34-file payload. The install archive uses lossless 7z compression and requires extraction with 7-Zip before running the existing launcher. Source remains in the canonical checkout; the published runtime beta tag is not rewritten for this packaging revision.

## Wolverine voice-pool transcript (October 2, 2026)

The two installed WAV pools have a filename-derived transcript and local match record in [VOICE-POOLS.md](VOICE-POOLS.md) and [wolverine-voice-pools.csv](wolverine-voice-pools.csv). The CSV lists all 24 clips with the recovered original MP3 filename, its recorded size, the installed WAV size, decoded duration and audio-envelope match evidence. The observed installed counts are Phase 1 = 13 and Phase 2 = 11; the older synthetic test expects 13/7. This documentation adds no audio binaries and changes no runtime or installation files.

## Shared garments, October 3, 2026

See GARMENT-ADOPTION.md. Source `7005449a19ccd7095786196abf51e98b1a462dbb` adopts clean Base `c49eea156ab3b6e989f22c52a128123850470dae` and its shape-preserving capsule/strain/sewing repair. Garment output is dynamic (4,068 vertices/7,764 triangles); CPU work remains asynchronous. Shared 15 CTest gates, 96 source states and 41 measured Geralt binding states passed. This adapter's strict production x86 build, immutable worker, actual native donor pose, strict resolver and hidden offscreen production HAL D3D9 draw passed; the latter verifies four materials, final vertex coverage and full binding/constants/state restoration. Installed C:/Games/X-Men Origins Wolverine/Binaries/d3d9.dll is SHA-256 `653D2362822C8F95DB52AB4FF8ACE4554AE325DDA52A71174FCB8306D81D415D` (30,655,488 bytes). The game was closed and only the DLL was replaced; all 48 settings/audio files were hash-checked unchanged. Prior A421 DLL is preserved exactly in `build/installed-backup-contact-20261003-164051/d3d9.dll` with a private local receipt and rollback path. Earlier FED backup remains in `build/installed-backup-20261003-135827/d3d9.dll`. No live Wolverine garment appearance or gameplay performance is claimed. The published beta remains unchanged; unrelated voice documentation/private audio are preserved.

## Moving sewn-end correction installed (October 3, 2026)

Canonical source `16affd49da5a122df776969574ca62a984b59425` consumes clean Base
`99ff741ea95f18ed84526c35a6c3f38a37d857b6`. The shared repair orients a moving
stitched ribbon endpoint only when measured translation cannot preserve both
physical sewing and the original capsule clearance; material width/thickness,
source numerical anatomy and clinical/audio behavior remain unchanged. The
strict canonical production x86 build, immutable worker, actual native donor
pose, strict resolver, production shader compiler and hidden offscreen HAL D3D9
render/restoration gates passed. Shared source/contact/captured-case results are
recorded in Base provenance and GARMENT-CONTACT-REPAIR.md; no live Wolverine
appearance or gameplay performance is claimed.

The candidate and installed `C:/Games/X-Men Origins Wolverine/Binaries/d3d9.dll`
are 30,661,120 bytes, SHA-256
`4F4900A5E70CE9BB127B46C3D7FE57EF74FFEACE8A5AE704D3DA1EFF6E2BA9A3`.
Wolverine was verified closed twice before replacing only this DLL. Previous
`653D2362822C8F95DB52AB4FF8ACE4554AE325DDA52A71174FCB8306D81D415D`
DLL is preserved exactly in
`build/installed-backup-moving-stitch-20261003-173646/d3d9.dll`; its ignored
receipt records the source/Base pins and all 48 current protected settings/audio
hashes. Every protected file remained unchanged. No game launch, physical input,
focus change or audio modification was performed. Published beta packages and
installer manifests remain unchanged; unrelated voice documentation is preserved.

Rollback with Wolverine closed: copy the verified DLL from that exact backup to
`C:/Games/X-Men Origins Wolverine/Binaries/d3d9.dll`, then confirm the previous
653D2362 hash. Preserve all preferences and audio.

## October 8 follow-up: repository rooms and performance

User reports the prototype mostly good but sluggish in jockstrap. The room recipe
and newer private tools are indexed by dev/sandbox and tools/iteration READMEs;
source inventory checks were refreshed. See docs/MERIDIAN-PERFORMANCE.md for
exact-build x86 CPU phase replay: clearance 10.1974 ms of 11.771 ms total, 24
historical poses, 240 measured evaluations. Native Update was 4.1958 ms and Draw
14.7202 ms; this does not establish human FPS. Prefer shared lower collision
resolution and validated previous-chart reuse before proxy-render optimizations.
Runtime, settings and rollback were not changed by this source/profiling audit.
The local recipe extensions and diagnostics are pending Git publication; do not
claim a fresh remote clone contains them until committed/pushed.
