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
