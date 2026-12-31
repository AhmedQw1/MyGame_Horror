S="C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad"; cd "$S"; i=0; mkdir -p run speed
for who in old new old new; do i=$((i+1)); idle=$(bash idle.sh); echo "$who idle $idle"; [ "$idle" -lt 300 ] && { echo "somebody is at the PC, stopping"; break; }
EXE="$S/game/MonsterSuit.exe"; [ $who = old ] && EXE="C:/Users/build/My project/Builds/Monster Suit/MonsterSuit.exe"
timeout 420 "$EXE" -msspeed "$S/speed/$i$who" -mspresets 0123 -screen-fullscreen 1 -screen-width 1920 -screen-height 1080 -logFile "$S/run/speed_$i$who.log" -msid speed$i -msport 7992 -mslanport 47992 >/dev/null 2>&1; grep "^\[Test\]" run/speed_$i$who.log | grep -v " doing " | cut -c1-220 | tail -25; done
