#!/bin/bash
# map, light, game: one after the other
S="C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad"; cd "$S"
date; bash unity.sh Factory.Build b37 | tail -4 | cut -c1-300; date; bash unity.sh Factory.Bake k25 | tail -6 | cut -c1-400; date
bash unity.sh Interface.Export e35 -out "$S/gameg/MonsterSuit.exe" | tail -4 | cut -c1-300; date
bash unity.sh Factory.Survey sv11 -out "$S/after23/views.txt" | tail -4 | cut -c1-900; cp "proj/Library/Check of the Costume Works.txt" after27/check_b37.txt; date
(cd proj && git checkout -- .vscode/settings.json ProjectSettings/ProjectSettings.asset 2>/dev/null); rm -rf proj/Assets/netcode-build-assets-temp
