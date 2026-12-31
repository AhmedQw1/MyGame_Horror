#!/bin/bash
# stylesheet.sh <picture folder> <out.png>   one page: the palette and six pictures from the game
S="C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad"; cd "$S"; d=$1; H="$S/c_$RANDOM.html"
sw() { echo "<div style='flex:1;background:#$1;height:96px;display:flex;flex-direction:column;justify-content:flex-end;padding:8px 10px;color:$3'><b>$2</b><span style='opacity:.75;font-size:14px'>#$1</span></div>"; }
pic() { echo "<div style='position:relative'><img src='file:///$S/$d/$1.png' style='width:100%;display:block'><span style='position:absolute;left:10px;bottom:8px;background:#0009;padding:3px 9px;border-radius:3px'>$2</span></div>"; }
{ echo "<body style='margin:0;background:#0c0b0a;color:#e9e2d2;font:17px Bahnschrift,sans-serif;width:1800px'><div style='padding:20px 24px 14px;font-size:34px'>Last matinee <span style='font-size:19px;opacity:.7'>&nbsp; a theater after closing: real, worn things, painted by colored stage lights</span></div><div style='display:flex;gap:4px;padding:0 4px'>"
sw FFB36B "Lamp gold" "#111"; sw 9FE0D8 "Pale teal" "#111"; sw B0182A "Curtain red" "#fff"; sw FF3B4E "Alarm red" "#111"; sw 7FA8FF "Stage blue" "#111"; sw 173A5E "Night blue" "#fff"; sw 8E2A32 "Brick red" "#fff"; sw 1F5560 "Painted teal" "#fff"; sw D89A30 "Brass yellow" "#111"
echo "</div><div style='display:grid;grid-template-columns:repeat(3,1fr);gap:4px;padding:4px'>"
pic Hall_m0_on "Sewing hall, power on"; pic Hall_m0_off "The same place, power off"; pic Clock_w90_off "Clock corridor, power off"; pic Fitting_w0_on "Fitting room"; pic player_face_on "A player"; pic hush_face_on "Mr. Hush"
echo "</div>"; } > "$H"
"/c/Program Files (x86)/Microsoft/Edge/Application/msedge.exe" --headless=new --disable-gpu --allow-file-access-from-files --user-data-dir="$S/edge$RANDOM" --window-size=1800,862 --hide-scrollbars --screenshot="$S/$2" "file:///$H" >/dev/null 2>&1; rm -f "$H"
