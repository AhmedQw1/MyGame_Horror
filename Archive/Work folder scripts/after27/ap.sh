#!/bin/bash
# ap.sh <game folder> <tag> <port>: numbers with and without the net, and pictures, all at the same time
S="C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad"; cd "$S"; o="$S/after27/ap_$2"; mkdir -p "$o/new" "$o/old" "$o/pics" "$o/low"
r() { d=$1; port=$2; shift 2; timeout 200 $G/MonsterSuit.exe -batchmode -logFile "$o/$d.log" -msscout "$o/$d" -msmode apron -mspower on -msres 640x360 -msport $port -mslanport 4$port -msid ap$port "$@" >/dev/null 2>&1; echo "== $d"; grep -h "\[Test\].*APRON\|^[A-Za-z]*Exception" "$o/$d.log" | sed 's/\[Test\] [0-9.]* //' | cut -c1-230; }
G=$1; r new $3 -mspreset 1 > "$o/new.txt" & r old $(($3+1)) -mspreset 1 -msapron off > "$o/old.txt" & r low $(($3+2)) -mspreset 0 -msrate 30 > "$o/low.txt" & wait
r pics $(($3+3)) -mspreset 2 -mspics 1 -mslamp 9 > "$o/pics.txt"; cat "$o/new.txt" "$o/old.txt" "$o/low.txt"; tail -2 "$o/pics.txt"; ls "$o/pics" | wc -l
