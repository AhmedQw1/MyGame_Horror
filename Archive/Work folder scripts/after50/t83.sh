#!/bin/bash
cd "C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad"; date +%T
bash after50/b70.sh 83
V="$(cat out50/speedspots.txt)"; for p in 1; do for g in game66b game82 game70 game66b game82 game70; do timeout 110 $g/MonsterSuit.exe -batchmode -msdraw 1 -logFile "$PWD/after50/cost/z.log" -msviews "$V" -mspower off -msshots "$PWD/after50/cost/x_$g" -mspreset $p -msres 1920x1080 -msid sp -msport 7831 -mslanport 47831 >/dev/null 2>&1; echo "$p $g $(grep -h 'VIEW' after50/cost/z.log | sed 's/.*out_//;s/ off fps//' | paste -sd' ')"; done; done; grep -h -i "exception\|shader.*error" after50/cost/z.log | head -5; date +%T
