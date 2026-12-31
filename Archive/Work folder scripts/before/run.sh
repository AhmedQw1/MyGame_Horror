cd "C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad"
timeout 1500 game/MonsterSuit.exe -batchmode -logFile before/see.log -msscout "$PWD/before/all" -msmode see -mspower start,off,on -mspreset 2 -msport 7841 -mslanport 47841 -msid sc0; echo "see exit $?"
timeout 1500 game/MonsterSuit.exe -batchmode -logFile before/chk.log -msscout "$PWD/before/check" -msmode check -mspower off -mspreset 0 -msport 7842 -mslanport 47842 -msid sc1; echo "check exit $?"
ls before/all | wc -l; grep "CHECK" before/chk.log | cut -c1-200
