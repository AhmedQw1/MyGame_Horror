#!/bin/bash
# sound book, then the game; the map stays as it is
S="C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad"; cd "$S"
date; bash unity.sh Sounds.Build sb41 | tail -6 | cut -c1-300; date
grep -qE "error CS" sb41.log && { echo "does not compile, stopped"; exit 1; }
bash unity.sh Interface.Export e41 -out "$S/game41/MonsterSuit.exe" | tail -4 | cut -c1-300; date
(cd proj && git checkout -- .vscode/settings.json ProjectSettings/ProjectSettings.asset 2>/dev/null; sed -i "s/bundleVersion: 0.3.2/bundleVersion: 0.3.3/" ProjectSettings/ProjectSettings.asset; git status --short | head -60); rm -rf proj/Assets/netcode-build-assets-temp
