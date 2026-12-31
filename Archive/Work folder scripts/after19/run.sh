#!/bin/bash
# the scripted walk first (its places then serve the look check), both on the new test game
S="C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad"; cd "$S"
timeout 2600 gamet/MonsterSuit.exe -batchmode -logFile "$S/after19/roam.log" -msscout "$S/after19/roam" -msmode roam -mspower on -mspreset 0 -msport 7862 -mslanport 47862 -msid sc2 >/dev/null 2>&1; echo "roam $?"; date
grep -h "ROAM" after19/roam.log | tail -30 | cut -c1-260; ls after19/roam
B=$(ls "$S"/after19/roam/*.bin 2>/dev/null | head -1)
timeout 3300 gamet/MonsterSuit.exe -batchmode -logFile "$S/after19/chk.log" -msscout "$S/after19/chk" -msmode check -mspower on -msres 640x360 -mspreset 2 -msport 7861 -mslanport 47861 -msid sc1 ${B:+-msspots "$B"} >/dev/null 2>&1; echo "check $?"; date; ls after19/chk
