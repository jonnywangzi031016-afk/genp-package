# How to Use genp-package

`genp-package` is an independent package repository for the generic **Patchbay** host: it contains the Patchbay data packages plus one optional Acrobat window helper under `tools/`. It does not include the host application. Read [DISCLAIMER.md](DISCLAIMER.md) before use and work only on software and devices you own or are authorized to modify.

## 1. Prerequisites

- Windows x64.
- A compatible installation of the separate open-source Patchbay host. **Patchbay v0.2.0 or newer is recommended** because it supports short module names and multi-select module import. Re-import framework `genp.filepatch` **1.4.0** from this package: it keeps automatic Creative Cloud shared-path discovery and adds `adobe.acrobat` to the framework scope so the Acrobat module can be admitted:
  <https://github.com/jonnywangzi031016-afk/Patchbay/releases/latest>
- Enough free disk space for backups. Patchbay creates managed backups for modified files.
- Target software versions matching the profiles listed below. Review the disclaimer and back up important files before importing or applying anything.

The packages in this repository are **unsigned**. Patchbay shows them under the local-development trust level; keep **Allow unsigned dev packages / 允许未签名的开发包** checked only after you have independently decided to trust the downloaded files.

## 2. Obtain the Packages

Use either method:

```powershell
git clone https://github.com/jonnywangzi031016-afk/genp-package.git
Set-Location .\genp-package
```

Or download the latest versioned ZIP from <https://github.com/jonnywangzi031016-afk/genp-package/releases> and extract it. Do not merge this repository into a Patchbay checkout; keep it in its own directory and import the packages through Patchbay.

## 3. Package Layout

```text
genp-package/
  LICENSE
  DISCLAIMER.md
  USAGE.md
  README.md
  packages-manifest.json
  frameworks/
    genp.filepatch-1.4.0-win-x64.pbfw
    genp.filepatch/win-x64/1.4.0/...   # unpacked framework files
  modules/
    acrobat-20270101.pbmd
    after-effects-20261227.pbmd
    bridge-20261227.pbmd
    creative-cloud-20261227.pbmd
    illustrator-20261227.pbmd
    lightroom-20261227.pbmd
    media-encoder-20261227.pbmd
    photoshop-20261227.pbmd
    premiere-pro-20261227.pbmd
    substance-3d-designer-20261227.pbmd
    genp.filepatch/win-x64/...         # unpacked software modules
  tools/
    acrobat-splash-guard/              # optional Acrobat startup-info-window watcher
```

- `.pbfw` is a framework package that implements the generic file-patching worker.
- `.pbmd` is a dated software-module package for one application. Its name uses only `<software>-<YYYYMMDD>`.
- The files under `frameworks/genp.filepatch/...` and `modules/genp.filepatch/...` are the readable, unpacked equivalents of the archives. For normal use, import the `.pbfw` and `.pbmd` files.
- `packages-manifest.json` lists every shipped file except itself, with its relative path, byte size, and SHA-256.

## 4. Verify the Download (Recommended)

Run PowerShell from the extracted/cloned `genp-package` directory:

```powershell
$manifest = Get-Content .\packages-manifest.json -Raw -Encoding UTF8 | ConvertFrom-Json
$bad = @()
foreach ($entry in $manifest.files) {
    $actual = (Get-FileHash -Algorithm SHA256 -LiteralPath $entry.file).Hash.ToLowerInvariant()
    if ($actual -ne $entry.sha256) {
        $bad += $entry.file
        Write-Warning "Hash mismatch: $($entry.file)"
    }
}
if ($bad.Count -eq 0) { Write-Host "All $(@($manifest.files).Count) listed files match." }
else { throw "Integrity check failed for $($bad.Count) file(s)." }
```

This detects accidental corruption or modification after packaging. It does not by itself prove that a rule is safe or lawful for your use.

## 5. Import with the Patchbay Desktop UI

1. Start Patchbay. Open **Manage...**.
2. On the **Frameworks** tab, click **Add Framework...**, navigate to this repository's `frameworks` folder, and select `genp.filepatch-1.4.0-win-x64.pbfw`. If an older `genp.filepatch` framework is installed, remove it first. Confirm `1.4.0` is listed as valid/admitted with runtime and platform `win-x64`.
3. Switch to the **Software Modules** tab and choose the `genp.filepatch` framework in the **Framework:** dropdown.
4. Click **Add Software Modules...** (Chinese UI: **添加软件模块（可多选）...**). In the file dialog select one, several, or all `.pbmd` files under `modules` using Ctrl/Shift-click or Ctrl+A. Example: select `photoshop-20261227.pbmd` and `creative-cloud-20261227.pbmd` together for a single batch import.
5. Patchbay validates and installs each selected package independently. Successfully installed modules appear as **admitted / 已准入**. If a selected file is invalid, the remaining valid packages are still installed and a summary lists the failed file and reason.
6. Select each module to review its supported applications and versions. Use the checkboxes to disable any application this module should not affect.
7. Close Manage and use **Refresh** if needed. The main Patchbay window shows scan results; the installed module inventory and supported versions are shown inside **Manage... → Software Modules**.

Import only the modules you need. For installations where multiple Adobe applications rely on shared Creative Cloud services, the `creative-cloud` module is normally imported too, but review its coverage limitation below.

### Automatic Creative Cloud shared-component scanning

Creative Cloud shared files are normally not under the same folder as the other Adobe applications. With framework `genp.filepatch` **1.4.0**, scanning the `creative-cloud-20261227` module automatically adds the standard machine-wide Adobe shared roots derived from Windows environment variables:

- `%CommonProgramFiles%\Adobe` and `%CommonProgramW6432%\Adobe` — typically `C:\Program Files\Common Files\Adobe` (for example CCX Start extensions under `UXP\extensions`).
- `%CommonProgramFiles(x86)%\Adobe` — typically `C:\Program Files (x86)\Common Files\Adobe` (for example AppsPanelBL, ContainerBL, HDpim and Genuine Validator under `Adobe Desktop Common`).
- `%ProgramFiles%\Common Files\Adobe` and `%ProgramFiles(x86)%\Common Files\Adobe` as equivalent fallbacks on different host bitness.

These roots are added only when the module being discovered contains `adobe.creative-cloud` profiles. They are deduplicated with user-selected roots, missing directories are ignored, and the user's selected application folders are still scanned as before. Therefore entering only a folder such as `D:\Software\Adobe` is sufficient: the next scan also checks the shared C: locations and shows Creative Cloud targets alongside the other applications. You do not need to type `C:\Program Files...` paths into **Folder path**.

## 6. Import with the Patchbay CLI

The CLI is installed separately by Patchbay. In the examples below, `$patchbay` is the path to `patchbay.exe` from the host's `cli` folder (or simply `patchbay` if it is on `PATH`).

```powershell
$patchbay = 'C:\path\to\patchbay\cli\patchbay.exe'

# 1. Install the framework.
& $patchbay framework install .\frameworks\genp.filepatch-1.4.0-win-x64.pbfw --allow-unsigned-dev

# 2. Install modules one by one. Adjust the list to only what you trust and need.
$modules = @(
    '.\modules\acrobat-20270101.pbmd',
    '.\modules\after-effects-20261227.pbmd',
    '.\modules\bridge-20261227.pbmd',
    '.\modules\creative-cloud-20261227.pbmd',
    '.\modules\illustrator-20261227.pbmd',
    '.\modules\lightroom-20261227.pbmd',
    '.\modules\media-encoder-20261227.pbmd',
    '.\modules\photoshop-20261227.pbmd',
    '.\modules\premiere-pro-20261227.pbmd',
    '.\modules\substance-3d-designer-20261227.pbmd'
)
foreach ($module in $modules) {
    & $patchbay module install $module --allow-unsigned-dev
}

# 3. Request admission/validation and inspect installed modules.
& $patchbay module list --framework genp.filepatch --allow-unsigned-dev
```

The multi-select file picker is a desktop UI feature; the CLI `module install` command installs one package per invocation, so use the loop above for a batch from the command line. Add `--lang en` or `--lang zh-CN` to CLI commands if you want to force the output language.

## 7. What Is Included

Catalog revision 49 contains **10 software modules and 57 profiles**. Versions listed are those declared by the package, and status reflects local verification only.

| Module file | Software | Profiles | Coverage and status |
|---|---|---:|---|
| `acrobat-20270101.pbmd` | Adobe Acrobat | 6 | New exact profiles for installed Acrobat 26.3.22210.0 (`Acrobat.dll`, `acrodistdll.dll`, `acrotray.exe`, `AdobeCollabSync.exe`) and NGL 1.17.0.7 helpers (`adobe_licensing_wf_acro.exe`, `adobe_licensing_wf_helper_acro.exe`). Effective rules from the GenP-Auto exact-build records reproduced all six complete patched SHA-256 values; the patched live install launched to its normal home screen without a subscription prompt. Framework 1.4.0 auto-installs the module's verified silent companion after a successful apply. PDF editing was not exercised. |
| `after-effects-20261227.pbmd` | Adobe After Effects | 5 | Inherited reviewed profile; installed build 27.0.1.10 matched the reviewed patched output and exact plan was verified. |
| `bridge-20261227.pbmd` | Adobe Bridge | 1 | Inherited reviewed profile; installed build 17.0.2.16 matched the reviewed patched output. |
| `creative-cloud-20261227.pbmd` | Adobe Creative Cloud shared components | 9 | Retained because it is a required shared runtime dependency. Includes a new exact `HDpim.dll 6.11.1.6` profile verified against the recovered signed original and reviewed patched output — see Section 9. |
| `illustrator-20261227.pbmd` | Adobe Illustrator 2027 | 2 | Newly verified exact profiles for installed build 31.0.1 (catalog executable version 31.0.1.8) and its UXP unified-panel bundle. Patched app passed create/save/export/reopen runtime automation. |
| `lightroom-20261227.pbmd` | Adobe Lightroom Classic / CC | 6 | Lightroom Classic 16.1 exact profile was added and verified on a workspace copy; installed target matched patched output. |
| `media-encoder-20261227.pbmd` | Adobe Media Encoder | 4 | Inherited reviewed profile enabled for default scanning; installed build 27.0.1.6 matched patched output. |
| `photoshop-20261227.pbmd` | Adobe Photoshop | 15 | Inherited reviewed profiles; installed build 28.1.0.12 and UXP targets matched reviewed patched outputs. |
| `premiere-pro-20261227.pbmd` | Adobe Premiere Pro | 8 | Inherited reviewed profiles enabled for default scanning; installed build 27.0.1.7 matched patched output. |
| `substance-3d-designer-20261227.pbmd` | Adobe Substance 3D Designer | 1 | New exact profile for build 16.1.2. Complete output hash verified; rebuilt executable opened the graph editor and 3D/2D views without a licensing popup during local testing. Save/export paths were not exhaustively regression-tested. |

This is not a complete catalog for all Adobe software. Illustrator 2027 was restored only after its installed executable and UXP asset were matched, patched and runtime-tested; Acrobat was reinstated with six exact profiles matched, patched and launch-smoke-tested on the installed build; InDesign and other unverified inherited modules remain removed.

### Notes on Adobe Acrobat 26.3.22210.0

The `acrobat-20270101` module contains six exact profiles for the installed Adobe Acrobat `26.3.22210.0` build and its two NGL `1.17.0.7` workflow helpers. Rules were taken from the GenP-Auto upstream config.ini (ConfigVer 4.2.2.20, main branch) exact-build records for the same builds; GenP-Auto's version-gated candidate lists contain rules that either belong to the disabled optional `Good1` rule (`EnableGood1=0`) or match zero times in these binaries, so each profile keeps only the rules that produce edits. Every profile reproduces the complete reviewed patched SHA-256:

- `acrobat.dll|26.3.22210.0` — rule `Acrobat3`; original `0E253BB427DDE852EA6F5E2059C588F5CC59E456C69B2A528AB1010BD639E719`, patched `D383D80262F0C7BF7B18AAE7DFCEEE7D96DB8EACB2EF5912F16C5958A98260F4`.
- `acrodistdll.dll|26.3.22210.0` — rules `Acrodist4`, `AcroNew2`; original `295A89E8D47644827D1309803C912E2B48113BF42DB08D0DD3EE50EE4B780FE9`, patched `0DAAF93E6FE938B3426B8FB1DBCC5F74317794E684D66D56610AD71647D499F2`.
- `acrotray.exe|26.3.22210.0` — rule `AcroNew2`; original `FF65B6F7F0893BDC6457A297AA68DCF202B363B8995897489B733400D0B17E1A`, patched `72A58CCB8DB537803B86E740DD80C64CBB330B384AE07312D884DFE993DA6209`.
- `adobecollabsync.exe|26.3.22210.0` (`AdobeCollabSync.exe`) — rules `Banner2`, `ValidateLicense2`; original `922D0DC5E34ACCFCCA36D68B5BB3BAC56DFE80959236F947B4DC30D518D36EE5`, patched `4994802F426877E5FA1448BD4E30291A5997E92FEED96B3E8978B0016EDCE0C8`.
- `adobe_licensing_wf_acro.exe|1.17.0.7` — rule `Acro_WF_B2`; original `60AFD41BFDB8F5C09D0EF9B3A503096ED50690846EBFDDD890FD5136A2B7EA8F`, patched `599295DC61BF4D3504659318B2CB0D568BF8441972AA1D51B07554D1A1290F48`.
- `adobe_licensing_wf_helper_acro.exe|1.17.0.7` — rule `Acro_Helper2`; original `872035DF05EF7587B55CB09BC250ACCE3132A505C686E8DC565C9F70014F70DB`, patched `7B75941D6F0D54048E9B8E41900C1C36012FFE57E1213223BA408553346601A8`.

The two NGL helpers live under `Acrobat DC\Acrobat\NGL\cefWorkflow\`. Patchbay applied the module to the live installation with complete output verification (8 edits across 6 files) and the patched Acrobat launched to its normal home screen; no subscription or licensing prompt appeared during a short observation window. Opening, editing and exporting PDF documents was not exercised. These profiles apply only to the exact original or patched hashes above; future Acrobat updates need new profiles.

#### Automatic silent companion (no extra steps)

On the exact-build Acrobat 26.3.22210.0, the startup info window may show "Getting subscription..." ("正在获取订阅...") and never close by itself even though the normal Acrobat window is already available behind it. The `acrobat-20270101` module carries `companion.json` and a hash-verified `helper\AcrobatSplashGuard.exe`. After a successful apply with framework `genp.filepatch` **1.4.0** (including `AlreadyApplied`), the framework **automatically** copies the helper to `%LOCALAPPDATA%\Programs\AcrobatSplashGuard\`, registers `HKCU\Software\Microsoft\Windows\CurrentVersion\Run\AcrobatSplashGuard` = `"<installed exe>" --resident`, and starts it hidden. The user only opens Patchbay, loads the module and clicks Patch; there is no extra program, shortcut or click.

The guard is completely silent: a WinExe with no console, tray icon, notification or window. It installs an out-of-context `WinEventHook` for `EVENT_OBJECT_SHOW`, pumps a tiny hidden message queue, runs one safety sweep every 5 seconds, and closes only a visible top-level window of an `Acrobat.exe` process whose title matches `Adobe Acrobat <version>` (for example `关于 Adobe Acrobat 26.0` / `About Adobe Acrobat 26.0`), excluding the main `Adobe Acrobat (64-bit)` window and class `AcrobatSDIWindow`. It does not modify, inject into, or add any byte to Acrobat. It stays resident silently so normal Acrobat launches from original shortcuts, the Start Menu, or a PDF are all covered. Measured impact: 15.6 ms CPU per 10 s with Acrobat closed (about 0.16% of one core), 0 ms per 10 s with Acrobat open, working set 19-24 MB, private memory about 16 MB.

```powershell
# Normally NOT needed: Patchbay framework 1.4.0 installs and starts the companion automatically.
# Manual install fallback (copies files, writes the --resident Run value, starts hidden):
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\tools\acrobat-splash-guard\Install.ps1
# Complete removal (stops the helper, removes the Run value, old launchers, installed files and log):
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\tools\acrobat-splash-guard\Uninstall.ps1
```

`Install.cmd` and `Uninstall.cmd` in the same folder are double-click wrappers. The guard writes `%LOCALAPPDATA%\AcrobatSplashGuard\guard.log`; framework installation failures are logged to `companion-install.log` in the same folder without changing the patch result. Rolling back a Patchbay run reverts only patched files and does not uninstall the companion. See `tools/acrobat-splash-guard/README.md` for matching rules and test notes.

### Notes on Adobe Illustrator 2027

The `illustrator-20261227` module contains exactly two profiles verified against the installed Illustrator 2027 build:

- `illustrator.exe|31.0.1.8` targets `Support Files\Contents\Windows\Illustrator.exe` (file version `31.0.1`, 55,907,320 bytes). Its six exact byte rules cover the license/status logic and produce the complete reviewed output hash:
  - Original SHA-256: `F5041E871F8C629606E9733494408E2448E04DDFBCA267087FAE085E6A6A155B`
  - Verified patched SHA-256: `F668C579D66C9135BFA73E109C7AC65CE8238961B89FEF91864F6998169E054F`
- `524.js|Illustrator 2027` targets `Support Files\Required\UXP\extensions\com.adobe.unifiedpanel\js\524.js`. One exact text rule changes the account-panel license-mode fallback to `PAID`:
  - Original SHA-256: `A9202B15474E4149F5C230D43BFBF89862513C80B4D26D245956D284C1E0A303`
  - Verified patched SHA-256: `F12B953F47E6FB3A127FF0ED501AFE85A85C4B902E48BFC7B6608E776062CBB3`

Local runtime validation on the patched installation started Illustrator with its main window responding. Illustrator COM automation then created a 240x180 document containing a rectangle, saved an AI file, exported a valid 240x180 PNG, reopened the AI file and read back one page item. No Adobe licensing workflow popup was observed. These hashes apply only to this exact build; other releases or already-modified files are not covered.

## 8. Typical Workflow in Patchbay

1. In the main window, choose the folder of the application you are authorized to test. Multiple roots can be separated with `;`.
2. Click **Scan** and review the results table. Already patched files should match the reviewed output hash and normally require no further action. Unsupported versions or unrecognized layouts appear as non-eligible/candidate states rather than being patched blindly.
3. Review every eligible target and the planned edits. Enable experimental or structural-relocation options only when you understand the reduced assurance.
4. Apply selected changes. Patchbay uses managed file transactions and records receipts with backups; keep those backups until you have verified normal application behavior.
5. If you need to undo a run, open **Receipts & Rollback...** and restore using the receipt created for that run. If an application fails after a patch, restore its backup before trying another profile or vendor update.

The exact commands and UI labels may evolve with Patchbay. This guide targets the host's v0.2.x interface.

## 9. Creative Cloud Coverage Notes

Creative Cloud is a shared dependency for other Adobe applications, which is why its module is included. It contains nine profiles: AppsPanelBL, HDpim 6.11.0.478, HDpim 6.11.1.6, ContainerBL variants, Genuine Validator, and three CCX Start text profiles.

- Reviewed installed targets that match the included original or patched hashes are recognized as patched.
- The new `HDpim 6.11.1.6` profile targets `Adobe Desktop Common\HDBox\HDpim.dll` (3,554,792 bytes) with three exact x86 rules: `Acc3HDPIM`, `PimCore1`, and `PimOSRange611`.
  - Recovered original SHA-256: `FE782426C5D675513933E249A63CE9103F864A0A7FF424005BF7522A2BE9544C`
  - Verified patched SHA-256: `1B65AB2C7E8F98C8A08559F0FC546BADE84E454C79179F83047654C435994F00`
  - The recovered original independently validates with a valid **Adobe Inc. Authenticode signature**. The installed modified file validates as `HashMismatch`, and reapplying the three rules reproduces its SHA-256 byte-for-byte. An installation that was already patched by an older GenP rule set is therefore recognized as `patched` instead of `adaptive-candidate`.
- HDpim is a shared Creative Cloud installer/update component. This validation did not perform a full Creative Cloud reinstall test. Coverage remains exact-hash and exact-version limited; other or newer HDpim builds are not automatically supported.
- Framework `1.4.0` finds these shared targets automatically through Creative Cloud auto-discovery. The automatic roots do not add new profiles.

## 10. Updating, Removing, and Recovering

- **Update:** import a newer dated `.pbmd` for the same software. Remove the old dated module if it is no longer needed. If replacing a package with the same identity, remove the old package first.
- **Remove:** use **Manage... → Software Modules → Remove Selected Software Module**, or the CLI `module remove <module-id> --framework genp.filepatch --allow-unsigned-dev`. Removing a package from Patchbay does not revert files already patched by an earlier run.
- **Recover patched files:** use the corresponding Patchbay run receipt/rollback or the managed backup. Always verify the restored file hash before relying on it.
- **Uninstall the host:** follow Patchbay's own documentation. `genp-package` is only data and has no uninstaller.

## 11. Notes on Substance 3D Designer 16.1.2

The new profile in `substance-3d-designer-20261227.pbmd` targets only the recorded executable hash:

- Original SHA-256: `47FF118CA7B732354697B37BF4B14670AC1B5BD3590E8B0AB37F8245A7E19328`
- Verified patched SHA-256: `F1AD43CDF5B7B319693EC87B73DB3A8B32D1CC2D5EBD60288B3B5F649702B8EA`
- Nine byte rules, fifteen edits. Patchbay's framework validated the exact complete output hash before the rebuilt executable was launched for local interoperability testing.

A different build, already modified file, or future update will not match this exact profile. Do not manually rename another executable and assume compatibility.

## 12. Troubleshooting

- **Unsigned package not admitted:** confirm Patchbay's **Allow unsigned dev packages** option is enabled and that the package was downloaded intact. Unsigned means there is no cryptographic publisher identity; it does not mean the package is safe.
- **Module shows as out-of-scope or incompatible:** update Patchbay to v0.2.0 or newer, install the framework from this repository, and confirm you selected a `.pbmd` compatible with the host platform. Older hosts or stale module copies may reject the current scope.
- **One file in a multi-select import failed:** the other valid selections are still installed. Read the summary shown by Patchbay and re-download or verify the failed file from `packages-manifest.json`.
- **Target status is patched / not eligible:** the file already matches the reviewed patched output; no additional edit is needed.
- **Application crashes or asks for licensing again after an update:** restore from backup/receipt and do not apply the old profile to the changed build. Coverage is exact-hash limited.
- **Need module details:** the main Patchbay window intentionally shows scan results only. Open **Manage... → Software Modules** to view modules, platforms, supported builds, and app preferences.

## 13. License and Disclaimer

Original repository packaging, documentation, metadata, and rule expressions are released under the MIT License in [LICENSE](LICENSE). See [DISCLAIMER.md](DISCLAIMER.md) for the full English legal disclaimer, warranty disclaimer, risk allocation, third-party trademark notice, and known coverage limitations. Third-party software and trademarks remain the property of their respective owners; the MIT License does not grant rights to them.
