#!/bin/bash
# pics.sh <game folder> <out folder> <power> <rooms a,b,c> [<rooms…> …] : photographs rooms, one game per list at the same time; then measures them
S="C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad"; cd "$S"; G=$1; O=$2; W=$3; shift 3; mkdir -p "$O/all"; p=8010; date
for r in "$@"; do p=$((p+1)); timeout 1500 $G/MonsterSuit.exe -batchmode -logFile "$S/$O/see$p.log" -msscout "$S/$O/all" -msmode see -mspower $W -msrooms "$r" -mspreset 2 -msport $p -mslanport 4$p -msid pc$p >/dev/null 2>&1 & done; wait; date
grep -ah "BOUNCE" $O/see*.log | sort | uniq -c; ls $O/all | wc -l; powershell -NoProfile -ExecutionPolicy Bypass -File dark.ps1 "$S/$O/all" "$S/$O/dark.csv"
