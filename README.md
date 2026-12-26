# Adobe-package

Private offline package collection for Patchbay. It contains one **framework** and eight **software modules**. Software modules are classified and named by software name plus date.

## Framework package

- `frameworks\genp.filepatch-1.0.0-win-x64.pbfw`
  - Framework: GenP FilePatch (`genp.filepatch`), version `1.0.0`, platform `win-x64`
  - ZIP container with `framework.json` and `bin\` at archive root
  - Scope contains the eight applications/components listed below; it does not contain any software modules.

## Software modules

Each file is a standard `.pbmd` ZIP container with `module.json` and `payload\pack.json` at its root. The file name is the software name plus date, for example `photoshop-20261227.pbmd`; there is no framework prefix or platform suffix.

| Module package | Software | Profiles | Verification status on this machine |
|---|---|---:|---|
| `modules\after-effects-20261227.pbmd` | Adobe After Effects | 5 | Installed build 27.0.1.10 matches the reviewed patched output; inherited reviewed profile, exact plan verified |
| `modules\bridge-20261227.pbmd` | Adobe Bridge | 1 | Installed build 17.0.2.16 matches the reviewed patched output; inherited reviewed profile |
| `modules\creative-cloud-20261227.pbmd` | Adobe Creative Cloud shared components | 8 | Required shared runtime dependency; restored after pruning. Partial coverage only — see below |
| `modules\lightroom-20261227.pbmd` | Adobe Lightroom (Classic / CC) | 6 | Lightroom Classic 16.1 exact profile added and verified on a workspace copy; installed target matches patched output |
| `modules\media-encoder-20261227.pbmd` | Adobe Media Encoder | 4 | Installed build 27.0.1.6 enabled for default scanning; exact plan verified; installed target matches patched output |
| `modules\photoshop-20261227.pbmd` | Adobe Photoshop | 15 | Installed build 28.1.0.12 and UXP targets match reviewed patched outputs; inherited reviewed profiles |
| `modules\premiere-pro-20261227.pbmd` | Adobe Premiere Pro | 8 | Installed build 27.0.1.7 enabled for default scanning; exact plan verified; installed target matches patched output |
| `modules\substance-3d-designer-20261227.pbmd` | Adobe Substance 3D Designer | 1 | New exact profile for installed 16.1.2 build 12187; complete output hash verified; rebuilt executable ran with graph editor and 3D/2D views responsive without licensing popup |

- Catalog revision 46: **48 profiles total across 8 software modules**.
- Unpacked equivalents are under `modules\genp.filepatch\win-x64\<software>-20261227\` for inspection or legacy manifest import.
- `packages-manifest.json` records every file's relative path, byte size and SHA-256.

## Creative Cloud coverage — important

Creative Cloud is retained because it is a shared dependency required by other Adobe applications. Removing it from the package made the local installation incomplete, so it has been restored from the reviewed catalog backup.

The restored `creative-cloud-20261227` module contains 8 profiles:

- `AppsPanelBL 6.11.0.479` — 11 byte rules
- `HDpim 6.11.0.478` — 8 byte rules (not a claim of support for the installed `6.11.1.6` binary)
- `ContainerBL 6.11.0.483` — 2 byte rules
- `ContainerBL 6.11.1.6` — 2 byte rules
- `adobe_genuine_validator.exe|8.3.0.49` — 1 byte rule
- `CCX Start 10.16.4 Home` — 1 text rule
- `CCX Start 10.16.5 Home` — 1 text rule
- `CCX Start 11.0.1 Home` — 1 text rule

Installed Creative Cloud targets that match these reviewed profiles are verified as patched. **Coverage is not complete:** installed `HDpim.dll 6.11.1.6` is only an adaptive-candidate with the older `6.11.0.478` profile and has no exact reviewed profile in this module. Do not describe Creative Cloud as fully cracked or fully covered.

## Removed to avoid misleading results

The following inherited modules were removed from both `Adobe-package` and the source catalog because they were not verified against software installed and working on this machine:

- `acrobat` (6 profiles)
- `illustrator` (5 profiles)
- `indesign` (6 profiles)

They remain archived under `dev/` and `archive/` only as history.

## Substance 3D Designer notes

- Original executable: SHA-256 `47FF118CA7B732354697B37BF4B14670AC1B5BD3590E8B0AB37F8245A7E19328`
- Patched executable: SHA-256 `F1AD43CDF5B7B319693EC87B73DB3A8B32D1CC2D5EBD60288B3B5F649702B8EA`
- Profile: `adobe substance 3d designer.exe|16.1.2` — 9 exact byte rules, 15 edits
- Rules: `Banner`, `Banner2_DS`, `CmpEax63`, `Profile2`, `ProfileExpired7C`, `ProfileExpired8A`, `ProfileExpired9`, `RunningVulture5_DS`, `ValidateLicense2`

## Import

1. Start Patchbay and open **Manage...**.
2. **Frameworks** tab → **Add Framework...** → select `frameworks\genp.filepatch-1.0.0-win-x64.pbfw`.
3. **Software Modules** tab → choose the installed framework → **Add Software Module...** → select the desired `modules\*.pbmd` files (for example `modules\photoshop-20261227.pbmd` and `modules\creative-cloud-20261227.pbmd`).
4. Keep **Allow unsigned dev packages** checked for these local unsigned packages and click **Refresh**.

Remove older module IDs before importing this refreshed set. This package is private and is not part of the public GitHub repository or public release.
