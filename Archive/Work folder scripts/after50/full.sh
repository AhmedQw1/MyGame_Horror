#!/bin/bash
# full.sh <n>: the whole round: map, baked light, game, map check, then all pictures and the drive
S="C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad"; cd "$S"; n=$1; date
bash unity.sh Factory.Build b$n | tail -2 | cut -c1-300; date
bash unity.sh Factory.Bake k$n | tail -2 | cut -c1-300; date
bash unity.sh Interface.Export e$n -out "$S/game$n/MonsterSuit.exe" | tail -2 | cut -c1-300; date
bash unity.sh Factory.Survey sv$n -out "$S/after50/views$n.txt" | tail -2 | cut -c1-300; cp "proj/Library/Check of the Costume Works.txt" after50/check_b$n.txt; head -1 after50/check_b$n.txt; date
(bash after50/pics.sh game$n after50/p${n}g after50/look_gate.txt 7911 2 1 & bash after50/pics.sh game$n after50/p${n}r after50/look_road.txt 7912 & wait)
bash after50/pics.sh game$n after50/p${n}c after50/look_gate.txt 7911 2 0
mkdir -p after50/d$n; timeout 260 "$S/game$n/MonsterSuit.exe" -batchmode -logFile "$S/after50/d$n/drive.log" -msauto solo -msarrive only -mspics 1 -msshots "$S/after50/d$n" -mspreset 2 -msres 1280x720 -screen-width 1280 -screen-height 720 -msat 212,224,232,640,652,664,846,858,866,870,874,878,882,886,890,894,898,902 -msid dr -msport 7915 -mslanport 47915 >/dev/null 2>&1; echo "drive $?"; grep -h "TRIP\|ARRIV" after50/d$n/drive.log | cut -c1-150; ls after50/d$n | wc -l; date
