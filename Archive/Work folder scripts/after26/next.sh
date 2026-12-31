#!/bin/bash
# game with the test switches, then: wrong coats on purpose, the online night with four, the walk and the look check
S="C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad"; cd "$S"
bash unity.sh Interface.Export e29 -out "$S/game/MonsterSuit.exe" | tail -2 | cut -c1-200; (cd proj && git checkout -- .vscode/settings.json ProjectSettings/ProjectSettings.asset 2>/dev/null); rm -rf proj/Assets/netcode-build-assets-temp; date
(bash nights.sh x1 1 6,7,3,0 8101 -mswrong 1 > run/x1.txt 2>&1 & bash nights.sh x2 2 6,7,3,0 8102 -mswrong 1 > run/x2.txt 2>&1 & (cd ct; EXE="$S/game/MonsterSuit.exe" timeout 2100 node crew.mjs whole4 > ../after26/whole4b.txt 2>&1) & (sed 's#after26/roam#after26/c/roam#g; s#after26/chk#after26/c/chk#g; s/8072/8112/; s/32288/32448/; s/8074/8114/; s/32296/32456/; s/sc5/sc7/; s/sc6/sc8/' after26/run.sh > after26/runc.sh; mkdir -p after26/c; bash after26/runc.sh > after26/runc.txt 2>&1) & wait)
date
