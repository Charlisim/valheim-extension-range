#!/usr/bin/env bash
# Builds the mod and writes dist/ExtensionRange-<version>.zip in the layout r2modman and Thunderstore expect.
set -euo pipefail
cd "$(dirname "$0")/.."

"${DOTNET:-dotnet}" build -c Release -nologo "$@"

version=$(sed -n 's/.*"version_number": *"\([^"]*\)".*/\1/p' thunderstore/manifest.json)
stage=$(mktemp -d)
trap 'rm -rf "$stage"' EXIT
cp build/ExtensionRange.dll thunderstore/manifest.json README.md CHANGELOG.md LICENSE "$stage/"
if [ -f thunderstore/icon.png ]; then
  cp thunderstore/icon.png "$stage/"
fi

mkdir -p dist
out="dist/ExtensionRange-$version.zip"
rm -f "$out"
(cd "$stage" && zip -q -r - .) > "$out"
echo "$out"
