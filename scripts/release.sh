#!/usr/bin/env bash
set -euo pipefail

if [[ $# -ne 1 ]]; then
  echo "Usage: $0 'release notes'" >&2
  exit 2
fi

ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
PACKAGE="${PACKAGE:-/tmp/CoderKearns.OuterWildsScrapyard.zip}"
NOTES="$1"

"$ROOT/scripts/build.sh"
VERSION="$(jq -er '.version | strings | select(length > 0)' "$ROOT/manifest.json")"
mkdir -p "$(dirname "$PACKAGE")"
rm -f "$PACKAGE"
(cd "$ROOT/bin/Debug" && zip -qr "$PACKAGE" manifest.json addon-manifest.json default-config.json OuterWildsScrapyard.dll planets)
gh release create "$VERSION" "$PACKAGE" --title "Outer Wilds Scrapyard $VERSION" --notes "$NOTES"
