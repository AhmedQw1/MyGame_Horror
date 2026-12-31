#!/bin/bash
cd "C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad"
node tostage.mjs | tail -1; bash unity.sh Interface.Export e84 -out "$PWD/game70/MonsterSuit.exe" | tail -1 | cut -c1-100
V="$(tr ';' '\n' < out50/speedspots.txt | grep -E "out_dark1|out_gas4_shop" | paste -sd';')"
timeout 560 game70/MonsterSuit.exe -batchmode -msdraw 1 -mscost parts -mslooks forest -logFile "$PWD/after50/cost/k84.log" -msviews "$V" -mspower off -msshots "$PWD/after50/cost/x" -mspreset 1 -msres 1920x1080 -msid sp -msport 7831 -mslanport 47831 >/dev/null 2>&1
grep -h "COST\|xception" after50/cost/k84.log | sed 's/.*COST out_//' | cut -c1-140
