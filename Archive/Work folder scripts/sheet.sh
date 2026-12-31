#!/bin/bash
# sheet.sh <out> <strip…>: strips of six square pictures, one below the other, without empty space
S="C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad"; cd "$S"; o=$1; shift; H="$S/sh_$RANDOM.html"; h="<body style='margin:0;background:#000;font:18px sans-serif;color:#fff'>"; n=0
for p in "$@"; do h="$h<div style='position:relative;height:300px'><img src='file:///$S/$p' style='width:1800px;height:300px;display:block;filter:brightness(1.35)'><span style='position:absolute;left:6px;top:4px;background:#000a;padding:2px 6px'>$(basename $p .jpg)</span></div>"; n=$((n+1)); done
echo "$h" > "$H"; timeout 40 "/c/Program Files (x86)/Microsoft/Edge/Application/msedge.exe" --headless=new --disable-gpu --allow-file-access-from-files --user-data-dir="$S/edge$RANDOM" --window-size=1800,$((n*300)) --hide-scrollbars --screenshot="$S/$o" "file:///$H" >/dev/null 2>&1; rm -f "$H"
