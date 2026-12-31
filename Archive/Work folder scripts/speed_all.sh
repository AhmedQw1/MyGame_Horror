#!/bin/bash
# speed_all.sh <game folder> <out folder>: speed inside and outside on all four presets, then the drive on all four. Only when nobody is at the PC.
S="C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad"; cd "$S"; G="$1"; D="$S/$2"; mkdir -p "$D"
free(){ i=$(bash idle.sh); [ "${i%%.*}" -ge 200 ] || { echo "somebody is at the PC ($i s)"; exit 3; }; }
free; timeout 460 "$S/$G/MonsterSuit.exe" -logFile "$D/speed.log" -msspeed "$D" -mspresets 0123 -screen-fullscreen 1 -screen-width 1920 -screen-height 1080 -msid sp -msport 7831 -mslanport 47831 >/dev/null 2>&1; grep -h "PRESET" "$D/speed.log" | cut -c1-900
for q in 0 1 2 3; do free; timeout 260 "$S/$G/MonsterSuit.exe" -logFile "$D/drive$q.log" -msauto solo -msarrive only -mspreset $q -msshots "$D/drive$q" -screen-fullscreen 1 -screen-width 1920 -screen-height 1080 -msid sp -msport 7831 -mslanport 47831 >/dev/null 2>&1; echo "drive $q"; grep -h "TRIP\|HITCH\|RESULT" "$D/drive$q.log" | cut -c1-200 | tail -12; done
