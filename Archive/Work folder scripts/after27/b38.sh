#!/bin/bash
# map, light, game: one after the other
S="C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad"; cd "$S"
date; bash unity.sh Factory.Build b38 | tail -4 | cut -c1-300; date; bash unity.sh Factory.Bake k26 | tail -6 | cut -c1-400; date
bash unity.sh Interface.Export e36 -out "$S/gameh/MonsterSuit.exe" | tail -4 | cut -c1-300; date
bash unity.sh Factory.Survey sv12 -out "$S/after23/views.txt" | tail -4 | cut -c1-900; cp "proj/Library/Check of the Costume Works.txt" after27/check_b38.txt; date
(cd proj && git checkout -- .vscode/settings.json ProjectSettings/ProjectSettings.asset 2>/dev/null; sed -i "s/bundleVersion: 0.3.0/bundleVersion: 0.3.1/" ProjectSettings/ProjectSettings.asset); rm -rf proj/Assets/netcode-build-assets-temp
