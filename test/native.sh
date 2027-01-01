#!/usr/bin/env bash
# Proves the limit: on Linux the WinForms build compiles, but must not start.
set -uo pipefail
cd "$(dirname "$0")"
dotnet build Demo || exit 1
if output=$(dotnet Demo/bin/Debug/net10.0-windows/Demo.dll 2>&1); then
  echo "UNEXPECTED: it started"; exit 1
fi
grep -q "Microsoft.WindowsDesktop.App" <<< "$output" && echo "as expected: no Windows Desktop runtime on Linux"
