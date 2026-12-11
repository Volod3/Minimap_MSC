#!/usr/bin/env bash
set -e
cd "$(dirname "$0")"
dotnet build -c Release
OUT="bin/Release/net35/Minimap.dll"
echo "Built: $OUT"
echo "Copy to: ~/.steam/steam/steamapps/common/My Summer Car/Mods/"
