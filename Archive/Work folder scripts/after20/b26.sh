#!/bin/bash
# map, light, game: one after the other
S="C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad"; cd "$S"
date; bash unity.sh Factory.Build b26 | tail -4 | cut -c1-300; date; bash unity.sh Factory.Bake k15 | tail -6 | cut -c1-400; date
bash unity.sh Interface.Export e21 -out "$S/gamet/MonsterSuit.exe" | tail -4 | cut -c1-300; date
bash unity.sh Factory.Survey sv2 -out "$S/after20/views.txt" | tail -4 | cut -c1-900; cp "proj/Library/Check of the Costume Works.txt" after20/check_b26.txt; date
(cd proj && git checkout -- .vscode/settings.json ProjectSettings/ProjectSettings.asset 2>/dev/null); rm -rf proj/Assets/netcode-build-assets-temp
