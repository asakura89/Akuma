#!/usr/bin/env bash
# Runs the database code natively on Linux, with and without the native SQLite package.
set -euo pipefail
cd "$(dirname "$0")"
for native in false true; do
  echo "== NoNative=$native"
  dotnet build Data -p:NoNative=$native -o "out/data-$native" -p:BaseIntermediateOutputPath="$PWD/out/obj-$native/"
  (cd "out/data-$native" && dotnet Data.dll)
done
