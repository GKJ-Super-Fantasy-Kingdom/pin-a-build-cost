# Current release

- Status — Local package verified.
- Package — PinABuildCost 0.2.5
- Game — Super Fantasy Kingdom 0.8.071
- ZIP filename — PinABuildCost-0.2.5.zip
- ZIP SHA-256 — 92bc38e439b06974bedc23fcb5f3eec2dbc3f89e33c8df1ad84d755fa16c81a4
- DLL SHA-256 — ce7085460ff3d37b35f382c47a60586c7b27722f8de5afa0833eaf9516e3b8c1
- Verified on — 2026-12-01
- Evidence scope — Installed game checks, package verification and managed-code equivalence with the live-tested candidate.

## Build and package inputs

- [Build project](../../PinABuildCost.csproj), [package recipe](../../package.py), [manifest](../../thunderstore/manifest.json), [player guide](../../thunderstore/README.md), and [icon](../../thunderstore/icon.png).
- Source revision 6668cac0f17eae15a29d17e979e337ff6d6c51ae. The package was built from an isolated clean revision against Steam build 27039786 and the BepInEx 5 loader.

## Verification

- Checked manifest, plugin name and version, archive member inventory, icon, README and license bytes.
- Compared the release DLL with the candidate. Managed signatures, method bodies, exception handlers, dependency references, and embedded resources matched after allowing for version metadata.
- The prior-version DLL loaded in the combined Human and Undead gameplay and Continue checks.
