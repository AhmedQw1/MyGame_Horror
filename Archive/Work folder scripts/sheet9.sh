#!/bin/bash
# sheet9.sh <folder> <out.png> <brightness> <columns> <name…>
S="C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad"; d=$1; o=$2; b=$3; c=$4; shift 4; w=$((1800/c)); H="$S/c_$RANDOM.html"
h="<body style='margin:0;background:#000;display:grid;grid-template-columns:repeat($c,1fr);gap:4px;font:14px sans-serif;color:#fff'>"
n=0; for f in "$@"; do h="$h<div style='position:relative'><img src='file:///$S/$d/$f.jpg' style='width:100%;display:block;filter:brightness($b)'><span style='position:absolute;left:6px;top:4px;background:#0008;padding:2px 6px'>$f</span></div>"; n=$((n+1)); done
echo "$h" > "$H"; rows=$(((n+c-1)/c)); "/c/Program Files (x86)/Microsoft/Edge/Application/msedge.exe" --headless=new --disable-gpu --allow-file-access-from-files --user-data-dir="$S/edge$RANDOM" --window-size=1800,$((rows*(w*9/16+4))) --hide-scrollbars --screenshot="$S/$o" "file:///$H" >/dev/null 2>&1; rm -f "$H"
