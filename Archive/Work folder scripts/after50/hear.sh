#!/bin/bash
# hear.sh <game> <out>: the ten listening places, two games side by side (about 4 minutes)
S="C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad"; cd "$S"; mkdir -p "$2"
one(){ timeout 330 $1/MonsterSuit.exe -batchmode -logFile "$S/$2/$4.log" -msviews "$3" -mspower off -mshear 40 -msshots "$S/$2" -mspreset 0 -msres 320x180 -msid he$4 -msport $4 -mslanport 4$4 >/dev/null 2>&1; echo "exit $?"; }
A=$(tr -d '\r\n' < after50/hear.txt | tr ';' '\n' | head -5 | paste -sd';'); B=$(tr -d '\r\n' < after50/hear.txt | tr ';' '\n' | tail -5 | paste -sd';')
one $1 $2 "$A" 7951 & one $1 $2 "$B" 7953 & wait; grep -h LOOPS $2/*.log | cut -c1-200; node after50/bands.mjs $2
