#!/bin/bash
S="C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad"; cd "$S"; n=$1; G=game$n
bash after50/full2.sh $n > after50/full$n.log 2>&1; tail -20 after50/full$n.log | cut -c1-200; grep -v "^ok\|^size" after50/check_b$n.txt | head -3 | cut -c1-240; [ -f $G/MonsterSuit.exe ] || exit 1; date +%T
mkdir -p after50/sight$n after50/sight${n}c after50/chk$n
( timeout 900 $G/MonsterSuit.exe -batchmode -logFile "$S/after50/sight$n/log.txt" -mssight "$S/after50/sight$n" -mspreset 1 -msid sg -msport 7841 -mslanport 47841 >/dev/null 2>&1; echo "sight exit $?"; grep -h "SIGHT END" after50/sight$n/log.txt ) &
( timeout 900 $G/MonsterSuit.exe -batchmode -logFile "$S/after50/chk$n/log.txt" -msscout "$S/after50/chk$n" -msmode check -mspower on -msres 640x360 -mspreset 2 -msport 7861 -mslanport 47861 -msid sc1 >/dev/null 2>&1; echo "check exit $?"; tail -5 after50/chk$n/log.txt | cut -c1-200 ) &
wait; date +%T; bash after50/hear.sh $G after50/hear$n; date +%T
