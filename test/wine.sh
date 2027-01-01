#!/usr/bin/env bash
# Runs the whole .NET 10 WinForms app under Wine, in its own prefix (not ~/.wine).
set -euo pipefail
cd "$(dirname "$0")"
out="$PWD/out/wine"
# single file on purpose: as loose files, Wine 11.23 fails to load System.Runtime.dll
dotnet publish Demo -c Release -r win-x64 --self-contained -p:PublishSingleFile=true \
  -p:IncludeNativeLibrariesForSelfExtract=true -o "$out"
export WINEPREFIX="${WINEPREFIX:-$PWD/out/wineprefix}" WINEDLLOVERRIDES="mscoree,mshtml=" WINEDEBUG=-all
trap 'wineserver -k || true' EXIT
cd "$out"
# log to a file: wineserver keeps a pipe open and the script would hang
timeout -k 5 60 wine ./Demo.exe > wine.log 2>&1 || { cat wine.log; exit 1; }
cat wine.log
