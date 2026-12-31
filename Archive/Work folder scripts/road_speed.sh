S="C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad"; cd "$S"; i=0; mkdir -p speed
for job in old:2 new:2 old:1 new:1 new:2 old:2; do who=${job%:*}; q=${job#*:}; i=$((i+1)); idle=$(bash idle.sh); [ "$idle" -lt 300 ] && { echo "somebody is at the PC, stopping"; break; }
EXE="$S/game/MonsterSuit.exe"; [ $who = old ] && EXE="C:/Users/build/My project/Builds/Monster Suit/MonsterSuit.exe"
timeout 240 "$EXE" -msauto solo -msarrive only -mspreset $q -screen-fullscreen 1 -screen-width 1920 -screen-height 1080 -msshots "$S/speed/road$i$who" -logFile "$S/run/road_$i$who.log" -msid road$i -msport 7993 -mslanport 47993 >/dev/null 2>&1; echo "$who preset $q: $(grep -E 'TRIP .* took|ARRIVED' run/road_$i$who.log | cut -c1-120 | tr '\n' '|')"; done
