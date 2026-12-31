#!/bin/bash
# walk, then look check on the new game, with a guard: stops itself when the laptop runs on battery and gets low
S="C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad"; cd "$S"
low() { powershell -NoProfile -Command '$b=Get-CimInstance Win32_Battery; if ($b.BatteryStatus -eq 1 -and $b.EstimatedChargeRemaining -lt 22) {"low"} else {"ok"}' | tr -d '\r'; }
go() { local t=$1; shift; timeout $t gamei/MonsterSuit.exe -batchmode "$@" >/dev/null 2>&1 & local p=$!; while kill -0 $p 2>/dev/null; do sleep 45; [ "$(low)" = low ] && { kill $p; echo "stopped: battery low"; exit 3; }; done; wait $p; }
date; [ -z "$SKIPWALK" ] && { go 2600 -logFile "$S/after27/d39/roam.log" -msscout "$S/after27/d39/roam" -msmode roam -mspower on -mspreset 0 -msport 8162 -mslanport 32488 -msid sc9; echo "walk $?"; date; grep -h "ROAM" after27/d39/roam.log | tail -30 | cut -c1-260; }
B=$(ls "$S"/after27/d39/roam/*open*.bin 2>/dev/null | head -1)
go 3300 -logFile "$S/after27/d39/chk.log" -msscout "$S/after27/d39/chk" -msmode check -mspower on -msres 640x360 -mspreset 2 -msport 8164 -mslanport 32496 -msid sc10 ${B:+-msspots "$B"}; echo "check $?"; date; ls after27/d39/chk
