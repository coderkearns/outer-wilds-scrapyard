#!/usr/bin/env bash
set -euo pipefail

ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
OWML="${OWML:-$HOME/.local/share/OuterWildsModManager/OWML}"
OUT="$ROOT/bin/Debug"

cd "$ROOT"
rm -rf "$OUT"
mkdir -p "$OUT/planets" "$OUT/optional"

mcs -target:library -langversion:latest \
  -out:"$OUT/OuterWildsScrapyard.dll" \
  -r:"$OWML/netstandard.dll" \
  -r:"$OWML/Assembly-CSharp.dll" \
  -r:"$OWML/OWML.Common.dll" \
  -r:"$OWML/OWML.ModHelper.dll" \
  -r:"$OWML/0Harmony.dll" \
  -r:"$OWML/UnityEngine.dll" \
  -r:"$OWML/UnityEngine.CoreModule.dll" \
  -r:"$OWML/UnityEngine.UIModule.dll" \
  -r:"$OWML/UnityEngine.UI.dll" \
  -r:"$OWML/UnityEngine.InputLegacyModule.dll" \
  -r:"$OWML/UnityEngine.TextRenderingModule.dll" \
  ./*.cs

cp manifest.json addon-manifest.json default-config.json "$OUT/"
cp planets/* "$OUT/planets/"
cp optional/* "$OUT/optional/"
