# How to Use genp-package

`genp-package` is an independent data-only package repository for the generic **Patchbay** host. It does not include the host application. Read [DISCLAIMER.md](DISCLAIMER.md) before use and work only on software and devices you own or are authorized to modify.

## 1. Prerequisites

- Windows x64.
- A compatible installation of the separate open-source Patchbay host. **Patchbay v0.2.0 or newer is recommended** because it supports short module names and multi-select module import. Re-import framework `genp.filepatch` **1.2.0** from this package for automatic Creative Cloud shared-path discovery:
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
    genp.filepatch-1.2.0-win-x64.pbfw
    genp.filepatch/win-x64/1.2.0/...   # unpacked framework files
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
    genp.filepatch/win-x64/...         # unpacked software modules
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
2. On the **Frameworks** tab, click **Add Framework...**, navigate to this repository's `frameworks` folder, and select `genp.filepatch-1.2.0-win-x64.pbfw`. If an older `genp.filepatch` framework is installed, remove it first. Confirm `1.2.0` is listed as valid/admitted with runtime and platform `win-x64`.
3. Switch to the **Software Modules** tab and choose the `genp.filepatch` framework in the **Framework:** dropdown.
4. Click **Add Software Modules...** (Chinese UI: **添加软件模块（可多选）...**). In the file dialog select one, several, or all `.pbmd` files under `modules` using Ctrl/Shift-click or Ctrl+A. Example: select `photoshop-20261227.pbmd` and `creative-cloud-20261227.pbmd` together for a single batch import.
5. Patchbay validates and installs each selected package independently. Successfully installed modules appear as **admitted / 已准入**. If a selected file is invalid, the remaining valid packages are still installed and a summary lists the failed file and reason.
6. Select each module to review its supported applications and versions. Use the checkboxes to disable any application this module should not affect.
7. Close Manage and use **Refresh** if needed. The main Patchbay window shows scan results; the installed module inventory and supported versions are shown inside **Manage... → Software Modules**.

Import only the modules you need. For installations where multiple Adobe applications rely on shared Creative Cloud services, the `creative-cloud` module is normally imported too, but review its coverage limitation below.

### Automatic Creative Cloud shared-component scanning

Creative Cloud shared files are normally not under the same folder as the other Adobe applications. With framework `genp.filepatch` **1.2.0**, scanning the `creative-cloud-20261227` module automatically adds the standard machine-wide Adobe shared roots derived from Windows environment variables:

- `%CommonProgramFiles%\Adobe` and `%CommonProgramW6432%\Adobe` — typically `C:\Program Files\Common Files\Adobe` (for example CCX Start extensions under `UXP\extensions`).
- `%CommonProgramFiles(x86)%\Adobe` — typically `C:\Program Files (x86)\Common Files\Adobe` (for example AppsPanelBL, ContainerBL, HDpim and Genuine Validator under `Adobe Desktop Common`).
- `%ProgramFiles%\Common Files\Adobe` and `%ProgramFiles(x86)%\Common Files\Adobe` as equivalent fallbacks on different host bitness.

These roots are added only when the module being discovered contains `adobe.creative-cloud` profiles. They are deduplicated with user-selected roots, missing directories are ignored, and the user's selected application folders are still scanned as before. Therefore entering only a folder such as `D:\Software\Adobe` is sufficient: the next scan also checks the shared C: locations and shows Creative Cloud targets alongside the other applications. You do not need to type `C:\Program Files...` paths into **Folder path**.

## 6. Import with the Patchbay CLI

The CLI is installed separately by Patchbay. In the examples below, `$patchbay` is the path to `patchbay.exe` from the host's `cli` folder (or simply `patchbay` if it is on `PATH`).

```powershell
$patchbay = 'C:\path\to\patchbay\cli\patchbay.exe'

# 1. Install the framework.
& $patchbay framework install .\frameworks\genp.filepatch-1.2.0-win-x64.pbfw --allow-unsigned-dev

# 2. Install modules one by one. Adjust the list to only what you trust and need.
$modules = @(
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

Catalog revision 48 contains **9 software modules and 51 profiles**. Versions listed are those declared by the package, and status reflects local verification only.

| Module file | Software | Profiles | Coverage and status |
|---|---|---:|---|
| `after-effects-20261227.pbmd` | Adobe After Effects | 5 | Inherited reviewed profile; installed build 27.0.1.10 matched the reviewed patched output and exact plan was verified. |
| `bridge-20261227.pbmd` | Adobe Bridge | 1 | Inherited reviewed profile; installed build 17.0.2.16 matched the reviewed patched output. |
| `creative-cloud-20261227.pbmd` | Adobe Creative Cloud shared components | 9 | Retained because it is a required shared runtime dependency. Includes a new exact `HDpim.dll 6.11.1.6` profile verified against the recovered signed original and reviewed patched output — see Section 9. |
| `illustrator-20261227.pbmd` | Adobe Illustrator 2027 | 2 | Newly verified exact profiles for installed build 31.0.1 (catalog executable version 31.0.1.8) and its UXP unified-panel bundle. Patched app passed create/save/export/reopen runtime automation. |
| `lightroom-20261227.pbmd` | Adobe Lightroom Classic / CC | 6 | Lightroom Classic 16.1 exact profile was added and verified on a workspace copy; installed target matched patched output. |
| `media-encoder-20261227.pbmd` | Adobe Media Encoder | 4 | Inherited reviewed profile enabled for default scanning; installed build 27.0.1.6 matched patched output. |
| `photoshop-20261227.pbmd` | Adobe Photoshop | 15 | Inherited reviewed profiles; installed build 28.1.0.12 and UXP targets matched reviewed patched outputs. |
| `premiere-pro-20261227.pbmd` | Adobe Premiere Pro | 8 | Inherited reviewed profiles enabled for default scanning; installed build 27.0.1.7 matched patched output. |
| `substance-3d-designer-20261227.pbmd` | Adobe Substance 3D Designer | 1 | New exact profile for build 16.1.2. Complete output hash verified; rebuilt executable opened the graph editor and 3D/2D views without a licensing popup during local testing. Save/export paths were not exhaustively regression-tested. |

This is not a complete catalog for all Adobe software. Illustrator 2027 was restored only after its installed executable and UXP asset were matched, patched and runtime-tested; Acrobat, InDesign and other unverified inherited modules remain removed.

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
- Framework `1.2.0` finds these shared targets automatically through Creative Cloud auto-discovery. The automatic roots do not add new profiles.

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
