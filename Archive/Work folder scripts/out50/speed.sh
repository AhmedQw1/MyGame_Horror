#!/bin/bash
# speed.sh <game folder> <name>: hidden, 1920x1080, Low Medium High: fixed spots outside, then the drive
S="C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad"; cd "$S"; D="$S/out50/speed_$2"; mkdir -p "$D"
heat(){ nvidia-smi --query-gpu=temperature.gpu --format=csv,noheader; }
for q in 0 1 2; do
 for k in views drive; do [ $(heat) -gt 62 ] && sleep 40; echo "preset $q $k, start $(heat) C"
 if [ $k = views ]; then A=(-msviews "$(cat out50/speedspots.txt)" -mspower off -msshots "$D/v$q"); else A=(-msauto solo -msarrive only -msshots "$D/d$q"); fi
 timeout 260 "$S/$1/MonsterSuit.exe" -batchmode -logFile "$D/$k$q.log" "${A[@]}" -mspreset $q -msres 1920x1080 -screen-width 1920 -screen-height 1080 -msid sp -msport 7831 -mslanport 47831 >/dev/null 2>&1
 grep -h "test on\|VIEW\|TRIP" "$D/$k$q.log" | cut -c1-150; done; done
