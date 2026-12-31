#!/bin/bash
S="C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad"; cd "$S"
timeout 900 game/MonsterSuit.exe -batchmode -logFile "$S/after16/chk.log" -msscout "$S/after16/chk" -msmode check -mspower on -msres 640x360 -mspreset 2 -msport 7861 -mslanport 47861 -msid sc1 >/dev/null 2>&1; echo "check $?"
timeout 1500 game/MonsterSuit.exe -batchmode -logFile "$S/after16/roam.log" -msscout "$S/after16/roam" -msmode roam -mspower on -mspreset 0 -msport 7862 -mslanport 47862 -msid sc2 >/dev/null 2>&1; echo "roam $?"
ls after16/chk after16/roam; grep -h "ROAM" after16/roam.log | tail -40
