S="C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad"; cd "$S"
for n in nightA nightB; do p=799$([ $n = nightA ] && echo 0 || echo 1); x=$([ $n = nightA ] && echo "-msarrive 1"); "$S/game/MonsterSuit.exe" -batchmode -nographics -logFile "$S/run/$n.log" -msauto solo $x -mslimit 2200 -msfps 60 -msid $n -msport $p -mslanport 4$p >/dev/null 2>&1 & done
ct/many.sh whole2 drive yard room net > run/t1.txt 2>&1; ct/many.sh whole4 hunted > run/t2.txt 2>&1; wait
grep -h RESULT run/t1.txt run/t2.txt; grep -hE "PHASE|RESULT|STALL|ORDER" run/night?.log crew/whole?/host.log | cut -c1-160
