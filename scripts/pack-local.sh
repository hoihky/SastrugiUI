#!/usr/bin/env bash
set -euo pipefail

ROOT="$(cd "$(dirname "$0")/.." && pwd)"
OUT="$ROOT/artifacts/packages"
CONFIG="${1:-Release}"

mkdir -p "$OUT"

pack() {
  echo "Packing $1..."
  dotnet pack "$ROOT/$1" -c "$CONFIG" -o "$OUT" \
    /p:Version=0.1.0-local \
    /p:PackageVersion=0.1.0-local \
    /p:ContinuousIntegrationBuild=true
}

pack src/SastrugiUI.Core/SastrugiUI.Core.csproj
pack src/SastrugiUI.Fonts/SastrugiUI.Fonts.csproj
pack src/SastrugiUI.Icons/SastrugiUI.Icons.csproj
pack src/SastrugiUI/SastrugiUI.csproj
pack src/SastrugiUI.Themes.Sastrugi/SastrugiUI.Themes.Sastrugi.csproj
pack src/SastrugiUI.Data/SastrugiUI.Data.csproj
pack src/SastrugiUI.Diagram/SastrugiUI.Diagram.csproj

echo "Local packages written to $OUT (version 0.1.0-local)"
