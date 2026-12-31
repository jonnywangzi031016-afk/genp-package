# genp-package

**Independent, open-source package data for the generic [Patchbay](https://github.com/jonnywangzi031016-afk/Patchbay) host.**

`genp-package` is its own repository. It is **not merged into Patchbay** and does not contain the Patchbay application. Patchbay is the generic host; this repository supplies a separate framework package and dated software modules that a user may choose to import.

> **Read before use:** [DISCLAIMER.md](DISCLAIMER.md) is the full English legal disclaimer. Use this repository only for educational, research, interoperability testing, or archival purposes on software and devices you own or are authorized to modify. No warranty is provided; you assume all risk.

## Legal Disclaimer

**genp-package is an independent, community-maintained collection of package data for the generic Patchbay host. It is provided strictly for educational, research, interoperability testing, and archival purposes only.**

- **No affiliation or endorsement.** This repository is not affiliated with, endorsed by, sponsored by, or connected to Adobe Inc., any Adobe product or service, the original GenP project, the Patchbay host project, or any other vendor, publisher, or community. All product names and trademarks belong to their respective owners.
- **No encouragement of unlawful use.** We do not encourage or support software piracy, copyright infringement, unauthorized access, or any unlawful use. Do not use this repository unless you own the affected software and devices or have clear permission to modify them, and unless your intended use is lawful in your jurisdiction. Modifying proprietary software may violate license agreements, terms of service, or local law.
- **No warranty.** This repository and every file in it are provided **"AS IS"** and **"AS AVAILABLE"**, without express or implied warranties of any kind, including merchantability, fitness for a particular purpose, title, non-infringement, accuracy, completeness, compatibility, or uninterrupted operation. No rule is guaranteed to work, remain available, or produce any particular result.
- **Your responsibility and risk.** You are solely responsible for reviewing packages, verifying hashes, determining whether your use is permitted, and backing up important files. File patching can corrupt software, cause crashes, break updates, or prevent applications from starting. Some modules are inherited or exact-version-only; coverage applies only to the original and patched hashes explicitly listed in each profile. Other builds and future updates remain uncovered unless a matching profile is added.
- **Limitation of liability.** To the fullest extent permitted by law, the authors, maintainers, and contributors are not liable for any direct, indirect, incidental, special, consequential, or exemplary damages, or for loss of data, profits, access, goodwill, or business, software or hardware damage, legal claims, or other harm arising from this repository or its use, even if advised of the possibility of such damage.

The complete legal notice, including third-party material and licensing scope, is in **[DISCLAIMER.md](DISCLAIMER.md)**. **By downloading, installing, importing, or using any part of this repository, you acknowledge that you have read and accepted this disclaimer and assume full responsibility for your actions and their consequences. If you do not agree, do not use it.**

## Documentation

- **[USAGE.md](USAGE.md)** — complete English installation, verification, multi-select import, CLI, rollback, coverage, and troubleshooting guide.
- **[DISCLAIMER.md](DISCLAIMER.md)** — independent-project statement, no-warranty terms, user responsibilities, known limitations, and liability disclaimer.
- **[LICENSE](LICENSE)** — MIT License for the original repository packaging, documentation, metadata, and rule expressions.
- **[packages-manifest.json](packages-manifest.json)** — byte sizes and SHA-256 hashes for all shipped files except the manifest itself.

## Latest package set

- Package release/manifest version: **0.2.7**
- Catalog revision: **48**
- Software modules: **9**
- Profiles: **51**
- Target host platform: **win-x64**
- Framework: `genp.filepatch` version `1.2.0` (`genp.filepatch-1.2.0-win-x64.pbfw`)
- Creative Cloud auto-discovery: when the Creative Cloud module is scanned, framework `1.2.0` automatically includes the machine-wide shared Adobe directories on both 64-bit and 32-bit Program Files paths. Users do not need to add C:\ shared-component paths to the scan box.

## Repository layout

```text
LICENSE
DISCLAIMER.md
USAGE.md
README.md
packages-manifest.json
frameworks/
  genp.filepatch-1.2.0-win-x64.pbfw
  genp.filepatch/win-x64/1.2.0/          # unpacked framework container
modules/
  after-effects-20261227.pbmd
  bridge-20261227.pbmd
  creative-cloud-20261227.pbmd
  illustrator-20261227.pbmd
  lightroom-20261227.pbmd
  media-encoder-20261227.pbmd
  photoshop-20261227.pbmd
  premiere-pro-20261227.pbmd
  substance-3d-designer-20261227.pbmd
  genp.filepatch/win-x64/                # unpacked module packages
```

Module archive names intentionally contain only `<software>-<YYYYMMDD>.pbmd`.

## Included software modules

| Module package | Software | Profiles | Verification and coverage |
|---|---|---:|---|
| `after-effects-20261227.pbmd` | Adobe After Effects | 5 | Inherited reviewed profile; installed build 27.0.1.10 matched reviewed patched output and exact plan was verified. |
| `bridge-20261227.pbmd` | Adobe Bridge | 1 | Inherited reviewed profile; installed build 17.0.2.16 matched reviewed patched output. |
| `creative-cloud-20261227.pbmd` | Adobe Creative Cloud shared components | 9 | Required shared dependency. New exact `HDpim.dll 6.11.1.6` profile covers the recovered Adobe-signed original and the verified patched output; other listed component profiles remain exact-build limited. |
| `illustrator-20261227.pbmd` | Adobe Illustrator 2027 | 2 | Newly verified on installed build 31.0.1. Six exact executable rules plus unified-panel text rule reproduced reviewed outputs; patched app passed create/save/export/reopen runtime automation. |
| `lightroom-20261227.pbmd` | Adobe Lightroom Classic / CC | 6 | Lightroom Classic 16.1 exact profile added and verified on a workspace copy; installed target matched patched output. |
| `media-encoder-20261227.pbmd` | Adobe Media Encoder | 4 | Inherited reviewed profile; installed build 27.0.1.6 matched reviewed patched output. |
| `photoshop-20261227.pbmd` | Adobe Photoshop | 15 | Inherited reviewed profiles; installed build 28.1.0.12 and UXP targets matched reviewed patched outputs. |
| `premiere-pro-20261227.pbmd` | Adobe Premiere Pro | 8 | Inherited reviewed profiles; installed build 27.0.1.7 matched reviewed patched output. |
| `substance-3d-designer-20261227.pbmd` | Adobe Substance 3D Designer | 1 | New exact profile for build 16.1.2. Output hash verified and local runtime test opened graph editor and 3D/2D views without licensing popup. |

These are the modules checked against software installed on the maintainer's machine. Adobe Illustrator 2027 was reinstated with only the two profiles verified against the installed build; Acrobat, InDesign and other unverified inherited modules remain removed. Creative Cloud is retained because shared Adobe components depend on it. Its `HDpim 6.11.1.6` exact profile was recovered by inverting the archived x86 patch on the installed file: the reconstructed original validates with a valid Adobe Inc. Authenticode signature, and reapplying the three rules reproduces the installed modified SHA-256 exactly. Coverage is still limited to the recorded hashes and versions.

## Quick start

1. Download/clone this repository separately from Patchbay. For normal use, install Patchbay **v0.2.0 or newer** from its own repository.
2. Optionally verify files using the PowerShell snippet in [USAGE.md](USAGE.md#4-verify-the-download-recommended).
3. In Patchbay open **Manage... → Frameworks → Add Framework...** and select `frameworks/genp.filepatch-1.2.0-win-x64.pbfw`.
4. Open **Manage... → Software Modules → Add Software Modules...** and multi-select the `.pbmd` files you need. Keep Patchbay's unsigned-development-packages option enabled because these packages are unsigned.
5. Review admitted modules and application selections, then scan only software you are authorized to modify. Review every plan and keep backups/receipts until you confirm normal application behavior.

Creative Cloud shared components commonly live under `C:\Program Files\Common Files\Adobe` and `C:\Program Files (x86)\Common Files\Adobe`, even when the other Adobe applications are installed on another drive. Framework **1.2.0** adds those standard locations automatically for the Creative Cloud module, so a scan rooted only at an application folder such as `D:\Software\Adobe` still reports Creative Cloud targets.

See **[USAGE.md](USAGE.md)** for full desktop/CLI instructions, integrity checking, rollback, coverage notes, and troubleshooting.

## Verify the complete file set

```powershell
$manifest = Get-Content .\packages-manifest.json -Raw -Encoding UTF8 | ConvertFrom-Json
foreach ($entry in $manifest.files) {
    $actual = (Get-FileHash -Algorithm SHA256 -LiteralPath $entry.file).Hash.ToLowerInvariant()
    if ($actual -ne $entry.sha256) { throw "Hash mismatch: $($entry.file)" }
}
Write-Host "All listed files verified."
```

## Updates and recovery

- Import newer dated modules for the same software; remove old dated modules when they are no longer needed.
- Removing a Patchbay module does not undo files already changed by a prior run. Use the corresponding Patchbay receipt/rollback or managed backup.
- Exact original and patched hashes apply only to the recorded builds. A vendor update or an already-modified file requires a matching reviewed profile; never assume forward compatibility.

## License and independence

Original repository packaging, documentation, metadata, and rule expressions are licensed under the **MIT License** — see [LICENSE](LICENSE). Third-party software, trademarks, and material remain the property of their respective owners; the MIT License does not grant rights to them.

This project is independent and is not affiliated with or endorsed by Adobe Inc., the original GenP project, Patchbay, or any vendor or community. See [DISCLAIMER.md](DISCLAIMER.md) for the complete English legal notice.
