#!/usr/bin/env bash
# Runs the original .NET Framework-style code on Linux with Mono.
set -euo pipefail
cd "$(dirname "$0")"
mkdir -p out/mono
mcs -target:winexe -out:out/mono/Demo.exe -r:System.Windows.Forms,System.Drawing ../../src/AkuForm/*.cs Demo/Program.cs
cd out/mono
timeout 40 mono Demo.exe
