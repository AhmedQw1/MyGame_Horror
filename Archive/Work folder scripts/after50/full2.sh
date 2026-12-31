#!/bin/bash
# full2.sh <n>: map, map check, baked light, game; then pictures of all spots, the drive, and what one hears at each place
S="C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad"; cd "$S"; n=$1; date +%T
node tostage.mjs | tail -1
bash unity.sh Factory.Build b$n | tail -2 | cut -c1-200; echo "build $(date +%T)"
bash unity.sh Factory.Survey sv$n -out "$S/after50/views$n.txt" | tail -1 | cut -c1-300; cp "proj/Library/Check of the Costume Works.txt" after50/check_b$n.txt; head -1 after50/check_b$n.txt; echo "check $(date +%T)"
bash unity.sh Factory.Bake k$n | tail -1 | cut -c1-200; echo "bake $(date +%T)"
bash unity.sh Interface.Export e$n -out "$S/game$n/MonsterSuit.exe" | tail -1 | cut -c1-200; echo "game $(date +%T)"
rm -rf after50/w$n; bash after50/look.sh after50/w$n 0 $(grep ",r[0-9-]" after50/more_spots.txt | cut -d, -f1 | paste -sd,) 1 | tail -1; echo "road spots $(date +%T)"
W=$(find after50/w$n -name world.txt | head -1); (echo "dummy,-9.00,2.00,-60.00,0.00,0.00"; cat "$W" | sort -u) | paste -sd';' > after50/look${n}r.txt
(bash after50/pics.sh game$n after50/p${n} after50/look82.txt 7911 2 0.4 & bash after50/pics.sh game$n after50/p${n}r after50/look${n}r.txt 7912 2 0 & wait)
mkdir -p after50/d$n; timeout 260 "$S/game$n/MonsterSuit.exe" -batchmode -logFile "$S/after50/d$n/drive.log" -msauto solo -msarrive only -mspics 1 -msshots "$S/after50/d$n" -mspreset 2 -msres 1280x720 -screen-width 1280 -screen-height 720 -msat 60,140,212,224,232,330,372,420,470,520,560,640,652,664,700,760,800,846,858,866,870,874,878,882,886,890,894,898,902 -msid dr -msport 7915 -mslanport 47915 >/dev/null 2>&1; echo "drive $?"; grep -h "TRIP\|ARRIV" after50/d$n/drive.log | cut -c1-150; echo "end $(date +%T)"
