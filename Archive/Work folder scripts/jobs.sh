#!/bin/bash
# jobs.sh <folder>: plays every job, the show and the events in parallel test games without Mr. Hush and without a picture.
S="C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad"; cd "$S"; D="$S/run/$1"; mkdir -p "$D"
run(){ n=$1; p=$2; shift 2; timeout 560 "$S/game/MonsterSuit.exe" -batchmode -nographics -logFile "$D/$n.log" -msauto solo -msfps 60 -mscalm 1 -msfast 2 -mslimit 540 -msid j$n -msport $p -mslanport 4$p "$@" >/dev/null 2>&1; }
run a 7911 -msplan 7,8,6 & run b 7912 -msplan 6,7,9 & run c 7913 -msplan 8,1,4 & run d 7914 -msplan 5,2,7 -msshow 8 & wait
grep -HE "RESULT|STALL|corrupt|Crash|^\w*Exception" "$D"/?.log | sed "s#.*/##" | cut -c1-200 | sort | uniq -c | head -30
