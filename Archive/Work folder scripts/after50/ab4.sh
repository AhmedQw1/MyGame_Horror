# ab.sh <old game> <new game>: both builds one after the other on every preset, so both meet the same computer
S="C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad"; cd "$S"; D="$S/after50/${4:-ab3}"; mkdir -p "$D"
( while true; do echo "$(date +%T) $(nvidia-smi --query-gpu=temperature.gpu,clocks.sm,power.draw,utilization.gpu,clocks_throttle_reasons.active --format=csv,noheader)"; sleep 2; done > "$D/gpu.txt" ) & W=$!
powershell -NoProfile -Command "'power ' + (Get-CimInstance Win32_Battery).BatteryStatus"
for q in 0 1 2; do for h in 1:$1 1:$2 2:$2 2:$1; do t=${h%%:*}; g=${h#*:}; for k in ${3:-views drive}; do
 n=0; while [ $(nvidia-smi --query-gpu=temperature.gpu --format=csv,noheader) -gt 64 ] && [ $n -lt 9 ]; do sleep 10; n=$((n+1)); done; echo "$(date +%T) $g preset $q $k"
 if [ $k = views ]; then A=(-msviews "$(cat out50/speedspots.txt)" -mspower off -msshots "$D/v$q$g$t"); else A=(-msauto solo -msarrive only -msfps 999 -msshots "$D/d$q$g$t"); fi
 timeout 260 "$S/$g/MonsterSuit.exe" -batchmode -msdraw 1 -logFile "$D/$k$q$g$t.log" "${A[@]}" -mspreset $q -msres 1920x1080 -screen-width 1920 -screen-height 1080 -msid sp -msport 7831 -mslanport 47831 >/dev/null 2>&1
 grep -h "VIEW\|TRIP Road took" "$D/$k$q$g$t.log" | cut -c1-110; done; done; done; kill $W
