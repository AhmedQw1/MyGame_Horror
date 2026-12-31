#!/bin/bash
# jobs.sh <folder>: plays every job, the show and the events in parallel test games without Mr. Hush and without a picture.
S="C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad"; cd "$S"; D="$S/run/$1"; mkdir -p "$D"
run(){ n=$1; p=$2; shift 2; timeout 560 "$S/game/MonsterSuit.exe" -batchmode -nographics -logFile "$D/$n.log" -msauto solo -msfps 60 -mscalm 1 -msfast 2 -mslimit 540 -msid j$n -msport $p -mslanport 4$p "$@" >/dev/null 2>&1; }
run a 7911 -msplan 7,6,9 & run b 7912 -msplan 6,7,0 & run c 7913 -msplan 2,3,5 -msside 1 & run d 7914 -msplan 9,7,6 -msshow 8 & wait
grep -HE "RESULT|STALL|SIDE QUEST|HITCH|corrupt|Crash|^\w*Exception" "$D"/?.log | sed "s#.*/##" | cut -c1-200 | sort | uniq -c | head -30
