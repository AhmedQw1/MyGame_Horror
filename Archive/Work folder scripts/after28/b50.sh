#!/bin/bash
# sound book and habits, then the game into <folder>
S="C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad"; cd "$S"; date
if [ "$2" = sounds ]; then bash unity.sh Sounds.Build sb50 | tail -5; bash unity.sh HabitsAsset.Make ha50 | tail -3; fi
bash unity.sh Interface.Export e50 -out "$S/$1/MonsterSuit.exe" | tail -4 | cut -c1-300; date
(cd proj && git checkout -- .vscode/settings.json ProjectSettings/ProjectSettings.asset "Assets/MonsterSuit/Prefabs/Glass of industrial_wall_lamp.asset" 2>/dev/null; git status --short | head -40); rm -rf proj/Assets/netcode-build-assets-temp
