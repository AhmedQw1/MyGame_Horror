#!/bin/bash
# ultra.sh <game folder> <out folder> <preset> <sets, with ; between> <places>: what each setting costs. Only when nobody is at the PC and it is plugged in.
S="C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad"; cd "$S"; G="$1"; D="$S/$2"; mkdir -p "$D"; i=$(bash idle.sh); [ "${i%%.*}" -ge 200 ] || { echo "somebody is at the PC ($i s)"; exit 3; }
b=$(powershell -NoProfile -Command "(Get-CimInstance Win32_Battery).BatteryStatus" | tr -d '\r\n '); [ "$b" = 2 ] || { echo "on battery ($b)"; exit 4; }
nvidia-smi --query-gpu=memory.used,utilization.gpu,clocks.gr,temperature.gpu --format=csv,noheader -l 1 > "$D/gpu.txt" 2>/dev/null & N=$!
timeout 420 "$S/$G/MonsterSuit.exe" -logFile "$D/ultra.log" -msspeed "$D" -mspresets "$3" -msown "$4" -msat "$5" -screen-fullscreen 1 -screen-width 1920 -screen-height 1080 -msid sp -msport 7831 -mslanport 47831 >/dev/null 2>&1; kill $N 2>/dev/null
grep -h "PRESET" "$D/ultra.log" | sed 's/.*PRESET/PRESET/' | cut -c1-260; sort -t, -k1 -n -r "$D/gpu.txt" | head -1; tail -3 "$D/gpu.txt"
