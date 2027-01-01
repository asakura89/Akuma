#!/usr/bin/env bash
# Runs the Avalonia version: natively by default, or the Windows build under Wine with "wine" as argument.
set -euo pipefail
cd "$(dirname "$0")"
if [ "${1:-}" = wine ]; then
  out="$PWD/out/avalonia-wine"
  dotnet publish Avalonia -c Release -r win-x64 --self-contained -p:PublishSingleFile=true \
    -p:IncludeNativeLibrariesForSelfExtract=true -o "$out"
  export WINEPREFIX="${WINEPREFIX:-$PWD/out/wineprefix}" WINEDLLOVERRIDES="mscoree,mshtml=" WINEDEBUG=-all
  trap 'wineserver -k || true' EXIT
  cd "$out"
  # log to a file: wineserver keeps a pipe open and the script would hang
  timeout -k 5 60 wine ./Avalonia.Demo.exe > wine.log 2>&1 || { cat wine.log; exit 1; }
  cat wine.log
else
  out="$PWD/out/avalonia"
  dotnet build Avalonia -o "$out"
  cd "$out"
  timeout 40 dotnet Avalonia.Demo.dll
fi
