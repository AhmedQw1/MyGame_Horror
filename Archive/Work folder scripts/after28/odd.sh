#!/bin/bash
# odd.sh <game folder> <tag> <port> <only> [more]: each behaviour alone
S="C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad"; cd "$S"; o="$S/after28/$2"; mkdir -p "$o"; G=$1; p=$3; only=$4; shift 4
timeout ${T:-420} $G/MonsterSuit.exe -batchmode -logFile "$o/$p.log" -msscout "$o/pics" -msmode odd -msonly $only -mspower on -msres 640x360 -msport $p -mslanport 4$p -msid od$p -mspreset ${PRE:-1} "$@" >/dev/null 2>&1
grep -h "\[Test\].*ODD\|^[A-Za-z.]*Exception" "$o/$p.log" | sed 's/\[Test\] [0-9.]* //' | cut -c1-420
