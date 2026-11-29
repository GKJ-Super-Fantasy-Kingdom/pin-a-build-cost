# Current release

- Status — Public release verified.
- Package — `GKJ-PinABuildCost 0.2.4`.
- Game — Super Fantasy Kingdom 0.8.069 and 0.8.070 for offline checks.
- ZIP filename — `PinABuildCost-0.2.4.zip`.
- ZIP SHA-256 — `4596d262cb1a6d88a55715c4f0c09583c6441bac9aef89ca184d12742f1c348b`.
- DLL SHA-256 — `35ec3b33cf97ee0f1414fa04eb50d77c55a073d017bbb4fff51ffb19b21ac830`.
- Verified on — 2026-11-29.

## Build and package inputs

- C# project and checks. [PinABuildCost.csproj](../../PinABuildCost.csproj) · [tests](../../tests)
- Package manifest, icon, and recipe. [thunderstore/manifest.json](../../thunderstore/manifest.json) · [thunderstore/icon.png](../../thunderstore/icon.png) · [package.py](../../package.py)
- Packaged README source. [thunderstore/README.md](../../thunderstore/README.md)
- Approved screenshots. [docs/screenshots](../../docs/screenshots)
- Working source license. [LICENSE](../../LICENSE)
- Existing release and test receipts. [docs/store-listing-verification.md](../../docs/store-listing-verification.md)

## Verification

- The approved ZIP passed the GKJ SFK package verifier, including manifest and assembly metadata, icon, exact member inventory, documentation, and tested DLL identity.
- The Release build passed 131 offline checks each on 0.8.069 and 0.8.070, and 134 on 0.8.070 with LoneBonfire 1.1.1.
- Approved screenshots show the default checklist and pin actions on 0.2.3. Exact-build screenshots of the 0.2.4 configuration choices remain pending. [Human at 1×](../screenshots/current/human-castle-pin-1x.png) · [Undead at 1.5×](../screenshots/current/undead-castle-pin-1p5x.png)

## Public Release

- Source commit `0842ba57f82eb834c83b324651064ce7372a7305`. [GitHub v0.2.4](https://github.com/GKJ-Super-Fantasy-Kingdom/pin-a-build-cost/tree/v0.2.4)
- Thunderstore reported 0.2.4 active and assigned to Mods in Super Fantasy Kingdom. Its exact download matched the approved ZIP byte for byte. The public icon also matched, with SHA-256 `dc30688e401197b18e50fc866638922f9cecc0ebc224907d852c6619b53f00af`. [Details](https://thunderstore.io/c/super-fantasy-kingdom/p/GKJ/PinABuildCost/) · [Download 0.2.4](https://thunderstore.io/package/download/GKJ/PinABuildCost/0.2.4/)
- Live Details show the configuration defaults, four compatibility links, and both 1920 × 1080 screenshots from the pinned GitHub revision. Public readback completed at 23:43 Philippine time on 2026-11-29.
