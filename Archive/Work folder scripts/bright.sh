#!/bin/bash
# bright.sh <folder> <out.png> <brightness> <name…>: like contact.sh, but brightened to see into the dark.
S="C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad"; d=$1; o=$2; b=$3; shift 3; h="<body style='margin:0;background:#000;display:grid;grid-template-columns:1fr 1fr;gap:4px;font:14px sans-serif;color:#fff'>"
n=0; for f in "$@"; do h="$h<div style='position:relative'><img src='file:///$S/$d/$f.jpg' style='width:100%;display:block;filter:brightness($b)'><span style='position:absolute;left:6px;top:4px;background:#0008;padding:2px 6px'>$f</span></div>"; n=$((n+1)); done
echo "$h" > "$S/contact.html"; rows=$(((n+1)/2)); "/c/Program Files (x86)/Microsoft/Edge/Application/msedge.exe" --headless=new --disable-gpu --allow-file-access-from-files --user-data-dir="$S/edge" --window-size=1600,$((rows*454)) --hide-scrollbars --screenshot="$S/$o" "file:///$S/contact.html" >/dev/null 2>&1
