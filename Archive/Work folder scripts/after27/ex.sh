#!/bin/bash
# ex.sh <number> <game folder>: only the game, the map stays as it is
S="C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad"; cd "$S"; date
bash unity.sh Interface.Export e$1 -out "$S/$2/MonsterSuit.exe" | tail -4 | cut -c1-300; date
(cd proj && git checkout -- .vscode/settings.json ProjectSettings/ProjectSettings.asset 2>/dev/null; git status --short | head -20); rm -rf proj/Assets/netcode-build-assets-temp
