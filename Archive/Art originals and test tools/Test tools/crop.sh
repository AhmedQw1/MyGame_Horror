#!/bin/bash
# crop.sh <picture> <out.png> <x> <y> <w> <h> <zoom> [brightness]: a magnified piece of a picture
S="C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad"; W=$(($5*$7)); H=$(($6*$7))
echo "<body style='margin:0;background:#000;overflow:hidden'><div style='width:${W}px;height:${H}px;overflow:hidden;position:relative'><img src='file:///$S/$1' style='position:absolute;left:$((-$3*$7))px;top:$((-$4*$7))px;zoom:1;transform-origin:0 0;transform:scale($7);image-rendering:pixelated;filter:brightness(${8:-1})'></div>" > "$S/crop.html"
"/c/Program Files (x86)/Microsoft/Edge/Application/msedge.exe" --headless=new --disable-gpu --allow-file-access-from-files --user-data-dir="$S/edge" --window-size=$W,$H --hide-scrollbars --screenshot="$S/$2" "file:///$S/crop.html" >/dev/null 2>&1
