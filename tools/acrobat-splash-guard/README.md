# Acrobat Splash Guard

Silent, event-driven companion for the `acrobat-20270101` software module. **It is installed, registered for sign-in and started automatically by framework 1.4.0 after a successful Patchbay apply — the user does not run any extra program, click any extra shortcut, or see any window, console, tray icon or prompt.**

## What it is for

The exact-build rules for Adobe Acrobat `26.3.22210.0` let the application start and show its normal home screen, but Acrobat may also show a startup info window captioned **"Getting subscription..."** (`正在获取订阅...`, `Abonnement wird abgerufen...`, ...). That window can stay open indefinitely instead of closing by itself; the main Acrobat window is already available behind it. The guard closes that one window automatically, normally within 0.1-1 second after it appears. It works for normal Acrobat launches from the original shortcuts, the Start Menu, or a PDF, because it stays resident as an invisible background helper.

## How it is activated (no extra user action)

The `acrobat-20270101` module now contains:

- `companion.json` at the module root — declares the companion (schema `patchbay.companion/1`);
- `helper/AcrobatSplashGuard.exe` — the verified helper binary;
- both files are listed with SHA-256 and size in `module.json`, so Patchbay verifies them at admission.

When the user opens Patchbay, loads the module and clicks **Patch** (whether files are actually changed or the result is `AlreadyApplied`), framework `genp.filepatch` 1.4.0 runs `FilePatchCompanion.Ensure` after a successful apply:

1. reads `companion.json` from the installed module directory;
2. verifies `helper/AcrobatSplashGuard.exe` against the SHA-256 in the companion descriptor and module manifest;
3. copies the helper to `%LOCALAPPDATA%\Programs\AcrobatSplashGuard\AcrobatSplashGuard.exe` (replacing an older running edition first);
4. writes `HKCU\Software\Microsoft\Windows\CurrentVersion\Run\AcrobatSplashGuard` = `"<installed path>" --resident`, so it survives sign-out/reboot;
5. starts it hidden. The helper is a WinExe without a console or any window. It is not a child job of the Patchbay worker and stays alive after the worker exits.

Modules without `companion.json` are unaffected by the framework change.

## Runtime behaviour

- **Silent:** no window, console, tray icon, notification, message box or taskbar entry.
- **Event-driven:** the resident helper installs an out-of-context `WinEventHook` for `EVENT_OBJECT_SHOW` and pumps its own tiny message queue (`PeekMessage`, 80 ms sleep). It does not poll processes or windows while idle. A safety sweep runs only once every 5 seconds, plus one sweep at startup to catch a window that was already visible before the hook was installed.
- **Low impact:** measured on the maintainer's machine with the final build: 15.6 ms of CPU over 10 seconds with Acrobat closed (about 0.16 % of one core), 0 ms over 10 seconds with Acrobat open, working set 19-24 MB, private memory about 16 MB.
- **Stays resident:** because there is no way to start a helper on every Acrobat launch without a resident trigger, the helper remains as an invisible idle process while the user is signed in. This is what removes all extra operations for the user. The earlier on-demand shortcut prototype is obsolete; its `(Guarded)` shortcuts are removed by the installer.
- **Respects rollback?** Rolling back a Patchbay run reverts only patched target files; it does not uninstall the companion. Use `Uninstall.ps1` (or `Uninstall.cmd`) to remove it.
- **Does not modify Acrobat:** no byte of Acrobat is changed beyond the six hash-verified patch targets; the guard is a separate user-mode watcher.

## Matching rule

A window is closed only when all of the following hold:

1. the owning process is named `Acrobat` (`Acrobat.exe`);
2. the window is visible, top-level, and its class is not `AcrobatSDIWindow` (the real main window class);
3. the title does not contain `(64-bit)`;
4. the title matches the product name plus a dotted version number: `Adobe\s+Acrobat\s+\d+(?:\.\d+)+`.

The startup info window is localized, so its observed title on the maintainer's machine is `关于 Adobe Acrobat 26.0`; English and other locales keep the Latin `Adobe Acrobat <version>` part (for example `About Adobe Acrobat 26.0`). Main window titles (`Adobe Acrobat (64-bit)`) and document titles (`name.pdf - Adobe Acrobat Pro (64-bit)`) are excluded by rules 2 and 3. Closing is a normal `WM_CLOSE` message, the same result as clicking the window's close button.

## Log and troubleshooting

One line per lifecycle event is appended to `%LOCALAPPDATA%\AcrobatSplashGuard\guard.log` (capped at 256 KiB):

```text
2027-01-01 02:14:18.510 resident guard started
2027-01-01 02:13:50.964 closed startup info window: pid=12980 title=关于 Adobe Acrobat 26.0
```

If the framework could not install or start the companion (for example a locked file), it writes `%LOCALAPPDATA%\AcrobatSplashGuard\companion-install.log` and the patch result is not changed.

Check the installed state:

```powershell
Get-Process AcrobatSplashGuard -ErrorAction SilentlyContinue
(Get-ItemProperty 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Run').AcrobatSplashGuard
# expected: "<...>\AcrobatSplashGuard.exe" --resident
Get-FileHash "$env:LOCALAPPDATA\Programs\AcrobatSplashGuard\AcrobatSplashGuard.exe" -Algorithm SHA256
```

## Files

| File | Purpose |
|---|---|
| `AcrobatSplashGuard.exe` | Silent event-driven resident helper (.NET Framework 4.x WinExe, 14,336 bytes, no console). SHA-256 `5E326FC119B6174471CAC33EB063D10CB9DAE804622A579FBBC2EA8AD2EADC45`. |
| `AcrobatSplashGuard.cs` | Full source. |
| `build.ps1` | Rebuilds the executable with the .NET Framework 4.x `csc.exe`; no SDK required. |
| `Install.ps1`, `Install.cmd` | Manual per-user install fallback (normally not needed: Patchbay does this automatically). Removes old `(Guarded)` shortcuts. |
| `Uninstall.ps1`, `Uninstall.cmd` | Stops the helper, removes the `Run` value, launchers, installed files and log. |

## Command line

```text
AcrobatSplashGuard.exe                 resident silent mode (same as --resident)
AcrobatSplashGuard.exe --resident      resident silent mode
AcrobatSplashGuard.exe --watch [sec]   transient watch of an already-starting Acrobat (diagnostics)
AcrobatSplashGuard.exe --launch [...]  transient guarded launch of Acrobat (diagnostics)
```

## Verification notes (2027-01-01)

- **Fresh auto-install through Patchbay:** with the helper process stopped, the installed copy deleted and the `Run` value removed, `patchbay run --framework genp.filepatch --module acrobat-20270101 --target <six files> --yes` returned `AlreadyApplied` (exit 0). After the CLI and its worker process exited, the installed exe existed with SHA-256 `5E326FC1...ADC45`, the `Run` value was `"C:\Users\Jonny\AppData\Local\Programs\AcrobatSplashGuard\AcrobatSplashGuard.exe" --resident`, and the helper process was still running (new pid, working set about 18 MB). `guard.log` recorded `resident guard started`.
- **Framework/module admission:** framework `genp.filepatch` 1.4.0 and module `acrobat-20270101` (payload `a925d839...`, content `f8a6cb99...`) were admitted by Patchbay CLI 0.2.0; the module archive contains `companion.json`, `helper/AcrobatSplashGuard.exe`, `module.json`, `payload/pack.json`.
- **Positive window test:** while the event-driven resident guard was running, a helper executable named `Acrobat.exe` showed a window titled `关于 Adobe Acrobat 26.0`; the guard closed it before the 1.2-second check and logged `closed startup info window: pid=12980 title=关于 Adobe Acrobat 26.0`.
- **Negative window test:** a window titled `Adobe Acrobat (64-bit)` from the same process name stayed open; no closure was logged.
- **Real Acrobat:** a normal launch of `D:\Software\Adobe\Acrobat DC\Acrobat\Acrobat.exe` (not a special shortcut) while the resident guard was running showed the `Adobe Acrobat (64-bit)` main window; the guard process remained alive and did not close it. CPU over the following 10 seconds was 0 ms; working set 24.2 MB.
- **Idle measurement:** with Acrobat closed, the event-driven guard used 15.6 ms CPU over 10 seconds, working set 19.1 MB, private memory 16.2 MB.
- **Limitation:** the real stuck info window appears intermittently and was not reproduced on demand during the automated tests; its observed title and process name are exactly what the positive window test imitates, and the `WM_CLOSE` action is the same one that dismissed the real stuck window manually earlier.

## Rebuild

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\build.ps1
```

The build uses only the C# compiler that ships with Windows (.NET Framework 4.x). The output is not digitally signed; Windows SmartScreen may warn on first run just like for any unsigned local executable.
