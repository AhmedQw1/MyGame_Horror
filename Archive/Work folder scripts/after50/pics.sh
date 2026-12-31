#!/bin/bash
# pics.sh <game folder> <out folder> <list> <port> [preset] [doors]: hidden pictures of the listed places
S="C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad"; cd "$S"; mkdir -p "$2"
timeout 280 "$S/$1/MonsterSuit.exe" -batchmode -logFile "$S/$2/$4.log" -msscout "$S/$2" -msmode see -mspower start -mspreset ${5:-2} -msdoors ${6:-0} -msres 1280x720 -screen-width 1280 -screen-height 720 -lookfile "$S/$3" -msport $4 -mslanport 4$4 -msid p$4 >/dev/null 2>&1; echo "exit $?"; ls "$S/$2" | grep -c jpg
