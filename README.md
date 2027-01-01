AkuForm
==========

Simple windows form ui.

.NET 10 on this branch
----------------------

WinForms only runs on Windows. On Fedora it builds, and runs under Wine.

| Script | What it does |
|---|---|
| `test/native.sh` | builds on Linux, proves it does not start there |
| `test/wine.sh` | runs the .NET 10 build under Wine |
| `test/mono.sh` | runs the same source with Mono (window drag does not work there) |

Pictures from the runs are in `test/screenshots/`.

`build.cmd` and `AkuForm.nuspec` still describe the old .NET Framework build and do not work on this branch.

Avalonia version
----------------

`AkuForm.Avalonia/` is the same small UI kit on Avalonia 12, which runs natively on Windows and Linux. The WinForms version stays next to it for comparison.

| Script | What it does |
|---|---|
| `test/avalonia.sh` | opens every dialog natively, presses the buttons, checks the answers |
| `test/avalonia.sh wine` | the same with the Windows build under Wine |

Differences from the WinForms version:

- `ShowDialog` is async: `Boolean ok = await new Confirm("...").ShowDialog<Boolean>(owner);`
- text is centered and wraps, dialogs grow with long messages
- no border color parameter, and the plain `AkuForm` has no black border line
