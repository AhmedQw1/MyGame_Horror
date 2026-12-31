S="C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad"; cd "$S"; date
node tostage.mjs; bash unity.sh Interface.Export e76 -out "$S/game75/MonsterSuit.exe" | tail -2 | cut -c1-200; date; ls -la game75/MonsterSuit_Data/Managed/Assembly-CSharp.dll
cp "$S/game75/MonsterSuit_Data/Managed/Assembly-CSharp.dll" "$S/game66b/MonsterSuit_Data/Managed/Assembly-CSharp.dll"
rm -rf after50/t2; mkdir -p after50/t2; V="$(cut -d';' -f1-3 out50/speedspots.txt)"
for g in game66b game75; do for r in 1920x1080 5120x2880; do
 timeout 100 $g/MonsterSuit.exe -batchmode -msdraw 1 -mspics 1 -logFile "$S/after50/t2/$g$r.log" -msviews "$V" -mspower off -msshots "$S/after50/t2/$g$r" -mspreset 2 -msres $r -screen-width 1920 -screen-height 1080 -msid sp -msport 7831 -mslanport 47831 >/dev/null 2>&1 & P=$!
 for i in 1 2 3 4 5 6; do sleep 3; nvidia-smi --query-gpu=clocks.sm,power.draw,utilization.gpu,temperature.gpu --format=csv,noheader; done; wait $P; echo "$g $r"; grep -h "VIEW\|NullRef" after50/t2/$g$r.log | cut -c1-100; ls -la after50/t2/$g$r | tail -3; done; done; date
