#!/bin/bash
# om.sh <game folder> <tag> <port>: the warning, the doors, the hints
S="C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad"; cd "$S"; o="$S/after27/om_$2"; mkdir -p "$o/on"
timeout 280 $1/MonsterSuit.exe -batchmode -logFile "$o/on.log" -msscout "$o/on" -msmode omen -mspower on -msres 640x360 -msport $3 -mslanport 4$3 -msid om$3 -mspreset 2 >/dev/null 2>&1; grep -h "\[Test\].*OMEN\|^[A-Za-z]*Exception" "$o/on.log" | sed 's/\[Test\] //' | cut -c1-230
