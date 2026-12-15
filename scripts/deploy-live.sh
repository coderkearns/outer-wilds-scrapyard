#!/usr/bin/env bash
set -euo pipefail

ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
OWML="${OWML:-$HOME/.local/share/OuterWildsModManager/OWML}"
MOD="$OWML/Mods/CoderKearns.OuterWildsScrapyard"

"$ROOT/scripts/build.sh"
mkdir -p "$MOD"
cp -a "$ROOT/bin/Debug/." "$MOD/"
