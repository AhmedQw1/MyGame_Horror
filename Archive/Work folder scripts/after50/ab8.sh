# ab8.sh <old game> <new game> <out> [presets]: eight turns per quality, without pauses, so the graphics card stays equally warm. The first run of each quality only warms it up.
S="C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad"; cd "$S"; D="$S/after50/$3"; mkdir -p "$D"; powershell -NoProfile -Command "'power ' + (Get-CimInstance Win32_Battery).BatteryStatus"
for q in ${4:-0 1 2}; do n=0; for g in $1 $1 $2 $2 $1 $1 $2 $2 $1; do
 timeout 200 "$S/$g/MonsterSuit.exe" -batchmode -msdraw 1 -logFile "$D/v$q$n.log" -msviews "$(cat out50/speedspots.txt)" -mspower off -msshots "$D/x" -mspreset $q -msres 1920x1080 -screen-width 1920 -screen-height 1080 -msid sp -msport 7831 -mslanport 47831 >/dev/null 2>&1
 [ $n -gt 0 ] && { echo "$(date +%T) $g preset $q views"; grep -h "VIEW" "$D/v$q$n.log" | cut -c1-110; }; n=$((n+1)); done; done
