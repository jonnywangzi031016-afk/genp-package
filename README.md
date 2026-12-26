# Adobe-package

Private offline package collection for Patchbay. It contains **frameworks** and **software modules**. Software modules are classified by **software name**: each dated module contains only the profiles for one application.

## Framework package

- `frameworks\genp.filepatch-1.0.0-win-x64.pbfw`
  - Framework: GenP FilePatch (`genp.filepatch`)
  - Version: `1.0.0`, platform `win-x64`
  - ZIP container with `framework.json` and `bin\` at archive root
  - The framework provides patching capabilities; it does not contain any software modules.

## Software modules

Each software module is a `.pbmd` ZIP container with `module.json` and `payload\pack.json` at archive root. Module IDs are `<software-slug>-20261223`.

| Software module package | Software | Profiles |
|---|---|---:|
| `modules\genp.filepatch-acrobat-20261223-win-x64.pbmd` | Adobe Acrobat | 6 |
| `modules\genp.filepatch-after-effects-20261223-win-x64.pbmd` | Adobe After Effects | 5 |
| `modules\genp.filepatch-bridge-20261223-win-x64.pbmd` | Adobe Bridge | 1 |
| `modules\genp.filepatch-creative-cloud-20261223-win-x64.pbmd` | Adobe Creative Cloud components | 8 |
| `modules\genp.filepatch-illustrator-20261223-win-x64.pbmd` | Adobe Illustrator | 5 |
| `modules\genp.filepatch-indesign-20261223-win-x64.pbmd` | Adobe InDesign | 6 |
| `modules\genp.filepatch-lightroom-20261223-win-x64.pbmd` | Adobe Lightroom (Classic / CC) | 6 |
| `modules\genp.filepatch-media-encoder-20261223-win-x64.pbmd` | Adobe Media Encoder | 4 |
| `modules\genp.filepatch-photoshop-20261223-win-x64.pbmd` | Adobe Photoshop | 15 |
| `modules\genp.filepatch-premiere-pro-20261223-win-x64.pbmd` | Adobe Premiere Pro | 8 |

- Catalog revision 43; 64 profiles total across 10 software modules.
- The unpacked equivalents are under `modules\genp.filepatch\win-x64\<software>-20261223\` for inspection or legacy manifest import.
- `packages-manifest.json` records every file's relative path, byte size and SHA-256.
- Local refresh notes: Lightroom Classic 16.1 has an exact profile; the installed After Effects 27.0.1.10, Media Encoder 27.0.1.6 and Premiere Pro 27.0.1.7 profiles are enabled for default scanning after exact output-hash re-verification. Creative Cloud `HDpim.dll 6.11.1.6` remains uncovered.

## Import

1. Start Patchbay and open **Manage...**.
2. **Frameworks** tab → **Add Framework...** → select `frameworks\genp.filepatch-1.0.0-win-x64.pbfw`.
3. **Software Modules** tab → choose the installed framework → **Add Software Module...** → select the desired `modules\*.pbmd` files.
4. Keep **Allow unsigned dev packages** checked for these local unsigned packages and click **Refresh**.

Remove old section modules (`cloud-20261223`, `design-20261223`, `motion-20261223`, `photography-20261223`) before importing the new software-name modules. This package is private and is not part of the public GitHub repository or public release.
