#!/bin/bash
# walk, then look check on the new game, with a guard: stops itself when the laptop runs on battery and gets low
S="C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad"; cd "$S"
low() { powershell -NoProfile -Command '$b=Get-CimInstance Win32_Battery; if ($b.BatteryStatus -eq 1 -and $b.EstimatedChargeRemaining -lt 45) {"low"} else {"ok"}' | tr -d '\r'; }
go() { local t=$1; shift; timeout $t game/MonsterSuit.exe -batchmode "$@" >/dev/null 2>&1 & local p=$!; while kill -0 $p 2>/dev/null; do sleep 45; [ "$(low)" = low ] && { kill $p; echo "stopped: battery low"; exit 3; }; done; wait $p; }
date; [ -z "$SKIPWALK" ] && { go 2600 -logFile "$S/after26/c/roam.log" -msscout "$S/after26/c/roam" -msmode roam -mspower on -mspreset 0 -msport 8112 -mslanport 32448 -msid sc7; echo "walk $?"; date; grep -h "ROAM" after26/c/roam.log | tail -30 | cut -c1-260; }
B=$(ls "$S"/after26/c/roam/*open*.bin 2>/dev/null | head -1)
go 3300 -logFile "$S/after26/c/chk.log" -msscout "$S/after26/c/chk" -msmode check -mspower on -msres 640x360 -mspreset 2 -msport 8114 -mslanport 32456 -msid sc8 ${B:+-msspots "$B"}; echo "check $?"; date; ls after26/c/chk
