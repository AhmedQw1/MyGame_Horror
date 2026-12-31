#!/bin/bash
# pairs.sh <out.png> <brightness> <before dir> <after dir> "<view>=<label>"…
S="C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad"; o=$1; b=$2; x=$3; y=$4; shift 4; H="$S/p_$RANDOM.html"; n=0
h="<body style='margin:0;background:#111;display:grid;grid-template-columns:1fr 1fr;gap:6px;font:20px Segoe UI,sans-serif;color:#fff'>"
for v in "$@"; do f=${v%%=*}; l=${v#*=}; for k in "$x:Before" "$y:After"; do h="$h<div style='position:relative'><img src='file:///$S/${k%%:*}/$f.jpg' style='width:100%;display:block;filter:brightness($b)'><span style='position:absolute;left:10px;top:8px;background:#000a;padding:4px 10px'>${k#*:}: $l</span></div>"; done; n=$((n+1)); done
echo "$h" > "$H"; "/c/Program Files (x86)/Microsoft/Edge/Application/msedge.exe" --headless=new --disable-gpu --allow-file-access-from-files --user-data-dir="$S/edge$RANDOM" --window-size=1800,$((n*510)) --hide-scrollbars --screenshot="$S/$o" "file:///$H" >/dev/null 2>&1; rm -f "$H"
