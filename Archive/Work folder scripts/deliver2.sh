#!/bin/bash
# deliver2.sh [go]: brings the arrival by car into the real project. Without "go" it only says what it would do. Keeps a full copy of the version before.
set -e
P="C:/Users/build/My project"; S="C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad"; A="$P/Assets/MonsterSuit"; K="$P/Builds/Backup before arrival by car 2026-12-23"
[ -e "$K" ] && { echo "backup is there already, stopping"; exit 1; }
hand=$(find "$P/Assets" -type f -newer "$A/Settings/Look Ultra.asset" ! -path "*/Settings/*" | head -5); [ -n "$hand" ] && { echo "changed since the last delivery, look first:"; echo "$hand"; exit 1; }
skip() { case "$1" in ./Editor/Check.cs*|./Editor/Levels.cs*|./Editor/HandLook.cs*|./Editor/Where.cs*|./Editor/Near.cs*|./Editor/RoadLook.cs*|./Art/Decals/Headlight_cookie.png*|./Art/Decals/Headlight_beam.png*|./Art/Decals/Headlight_wide.png*) return 0;; esac; return 1; }
cd "$S/proj/Assets/MonsterSuit"; new=(); over=()
while IFS= read -r f; do skip "$f" && continue; if [ ! -e "$A/$f" ]; then new+=("$f"); elif ! cmp -s "$f" "$A/$f"; then over+=("$f"); fi; done < <(find . -type f)
echo "new ${#new[@]}, changed ${#over[@]}"; echo "only in the real project:"; (cd "$A"; find . -type f) | while IFS= read -r f; do [ -e "$f" ] || echo "  $f"; done | head -20
[ "$1" = go ] || { printf '%s\n' "${new[@]}" | grep -v "\.meta$" | head -60; exit 0; }
mkdir -p "$K"; cp -r "$A" "$K/MonsterSuit"; echo "backup $(du -sm "$K" | cut -f1) MB"
for f in "${new[@]}" "${over[@]}"; do mkdir -p "$A/$(dirname "$f")"; cp "$f" "$A/$f"; done; echo "brought over"
Z="$P/ArtSource/Costume Works/car and road"; mkdir -p "$Z"; cp -n "$S"/van/van.py "$S"/van/round.py "$S"/snd/car.py "$S"/snd/mixcar.py "$S"/road/signs.mjs "$Z/"; cp -rn "$S"/tree/*.py "$Z/" 2>/dev/null || true; ls "$Z"
