# Adobe-package

Private offline package collection for Patchbay. It contains one **framework** and seven **software modules** that have been checked against software installed on this machine. Software modules are classified and named by software name plus date.

## Framework package

- `frameworks\genp.filepatch-1.0.0-win-x64.pbfw`
  - Framework: GenP FilePatch (`genp.filepatch`), version `1.0.0`, platform `win-x64`
  - ZIP container with `framework.json` and `bin\` at archive root
  - Scope is limited to the seven applications listed below; it does not contain any software modules.

## Software modules

Each file is a standard `.pbmd` ZIP container with `module.json` and `payload\pack.json` at its root. The file name is exactly the software name plus date, for example `photoshop-20261227.pbmd`; there is no framework prefix or platform suffix.

| Module package | Software | Profiles | Verification on this machine |
|---|---|---:|---|
| `modules\after-effects-20261227.pbmd` | Adobe After Effects | 5 | Installed build 27.0.1.10 recognized as the reviewed patched output; exact plan verified |
| `modules\bridge-20261227.pbmd` | Adobe Bridge | 1 | Installed build 17.0.2.16 recognized as the reviewed patched output |
| `modules\lightroom-20261227.pbmd` | Adobe Lightroom (Classic / CC) | 6 | Lightroom Classic 16.1 exact profile added and verified on a workspace copy; installed target recognized as patched |
| `modules\media-encoder-20261227.pbmd` | Adobe Media Encoder | 4 | Installed build 27.0.1.6 enabled for default scanning; exact plan verified; installed target recognized as patched |
| `modules\photoshop-20261227.pbmd` | Adobe Photoshop | 15 | Installed Photoshop 2027 build 28.1.0.12 and UXP targets recognized as reviewed patched outputs |
| `modules\premiere-pro-20261227.pbmd` | Adobe Premiere Pro | 8 | Installed build 27.0.1.7 enabled for default scanning; exact plan verified; installed target recognized as patched |
| `modules\substance-3d-designer-20261227.pbmd` | Adobe Substance 3D Designer | 1 | New exact profile for installed 16.1.2 build 12187; complete output hash verified; rebuilt executable ran with graph editor and 3D/2D views responsive without licensing popup |

- Catalog revision 45: **40 profiles total across 7 retained software modules**.
- Unpacked equivalents are under `modules\genp.filepatch\win-x64\<software>-20261227\` for inspection or legacy manifest import.
- `packages-manifest.json` records every file's relative path, byte size and SHA-256.

## Removed to avoid misleading results

The following inherited modules were removed from both `Adobe-package` and the source catalog because they were not verified against software installed and working on this machine:

- `acrobat` (6 profiles)
- `illustrator` (5 profiles)
- `indesign` (6 profiles)
- `creative-cloud` (8 profiles; `HDpim.dll 6.11.1.6` was also still uncovered)

They should not be presented as newly cracked or verified modules. The archived earlier package revisions are kept under `dev/` and `archive/` only as history.

## Substance 3D Designer notes

- Original executable: SHA-256 `47FF118CA7B732354697B37BF4B14670AC1B5BD3590E8B0AB37F8245A7E19328`
- Patched executable: SHA-256 `F1AD43CDF5B7B319693EC87B73DB3A8B32D1CC2D5EBD60288B3B5F649702B8EA`
- Profile: `adobe substance 3d designer.exe|16.1.2` — 9 exact byte rules, 15 edits
- Rules: `Banner`, `Banner2_DS`, `CmpEax63`, `Profile2`, `ProfileExpired7C`, `ProfileExpired8A`, `ProfileExpired9`, `RunningVulture5_DS`, `ValidateLicense2`

## Import

1. Start Patchbay and open **Manage...**.
2. **Frameworks** tab → **Add Framework...** → select `frameworks\genp.filepatch-1.0.0-win-x64.pbfw`.
3. **Software Modules** tab → choose the installed framework → **Add Software Module...** → select the desired `modules\*.pbmd` files (for example `modules\photoshop-20261227.pbmd`).
4. Keep **Allow unsigned dev packages** checked for these local unsigned packages and click **Refresh**.

Remove older module IDs before importing this refreshed set. This package is private and is not part of the public GitHub repository or public release.
