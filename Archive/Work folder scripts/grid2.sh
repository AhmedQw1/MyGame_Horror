#!/bin/bash
# grid.sh <out.png> <columns> <brightness> "<path with ending>=<label>"…   paths from S
S="C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad"; o=$1; c=$2; b=$3; shift 3; w=$((1800/c)); H="$S/c_$RANDOM.html"
h="<body style='margin:0;background:#000;display:grid;grid-template-columns:repeat($c,1fr);gap:4px;font:15px sans-serif;color:#fff'>"; n=0
for p in "$@"; do h="$h<div style='position:relative'><img src='file:///$S/${p%%=*}' style='width:100%;display:block;filter:brightness($b)'><span style='position:absolute;left:6px;top:4px;background:#000a;padding:2px 6px'>${p#*=}</span></div>"; n=$((n+1)); done
echo "$h" > "$H"; "/c/Program Files (x86)/Microsoft/Edge/Application/msedge.exe" --headless=new --disable-gpu --virtual-time-budget=20000 --allow-file-access-from-files --user-data-dir="$S/edge$RANDOM" --window-size=1800,$(((n+c-1)/c*(w*9/16+4))) --hide-scrollbars --screenshot="$S/$o" "file:///$H" >/dev/null 2>&1; rm -f "$H"; ls -la "$S/$o" | cut -c30-
