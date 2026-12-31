#!/bin/bash
# walk.sh <folder> [parts]: the automatic player walks through every room, in parts at the same time, and the test of what is left out
cd "C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad"; n=${2:-2}; mkdir -p $1/sight
for i in $(seq 1 $n); do mkdir -p $1/w$i; timeout 280 game1/MonsterSuit.exe -logFile $1/w$i/log.txt -mswalk "$PWD/$1/w$i" -mspart $i/$n -msfast 2 -mspreset 0 -msid wk$i -msport 78$((40+i)) -mslanport 78$((50+i)) -screen-fullscreen 0 -screen-width 800 -screen-height 450 >/dev/null 2>&1 & done
[ -z "$NOSIGHT" ] && timeout 280 game1/MonsterSuit.exe -logFile $1/sight/log.txt -mssight "$PWD/$1/sight" -mspreset 0 -msid sg -msport 7861 -mslanport 7862 -screen-fullscreen 0 -screen-width 640 -screen-height 360 >/dev/null 2>&1 &
wait; for i in $(seq 1 $n); do grep "WALK\|USE\|SLIDE\|LIFT\|TOUR\|STUCK\|CANNOT\|NO FLOOR\|FAIL\|Exception" $1/w$i/log.txt | grep -v "WALK ok" | cut -c1-240 | head -40; grep -c "WALK ok" $1/w$i/log.txt; done; grep "SIGHT\|Exception\|FAIL" $1/sight/log.txt | cut -c1-260 | tail -45
