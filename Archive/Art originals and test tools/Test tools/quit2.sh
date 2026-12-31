#!/bin/bash
# quit2.sh <name>: two players, the friend leaves in the middle of the drive
S="C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad"; cd "$S"; n=$1; mkdir -p shots/$n
for i in 0 1; do m=client; [ $i = 0 ] && m=host; timeout 200 game/MonsterSuit.exe -screen-fullscreen 0 -screen-width 640 -screen-height 360 -logFile "$S/run/${n}_$i.log" -msauto $m -msplayers 2 -mspreset 0 -msfps 30 -mslimit 180 -msarrive only -msquit ${Q:-1} -msport ${2:-7777} -msshots "$S/shots/$n" >/dev/null 2>&1 & done; wait
for i in 0 1; do echo "== $i"; grep -E "TRIP|LEAVE|Exception|^  at MonsterSuit| end$|RESULT" run/${n}_$i.log | grep -v Entities | cut -c1-200 | uniq | head -30; done
