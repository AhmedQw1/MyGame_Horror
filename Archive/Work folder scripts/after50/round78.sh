S="C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad"; cd "$S"; node tostage.mjs; bash after50/full.sh 78
mkdir -p after50/after_spots78 after50/sight78; bash after50/pics.sh game78 after50/after_spots78 out50/spots.txt 7913 2 0
timeout 900 game78/MonsterSuit.exe -batchmode -logFile "$S/after50/sight78/log.txt" -mssight "$S/after50/sight78" -msonly outside -mspreset 1 -msid sg -msport 7841 -mslanport 47841 >/dev/null 2>&1; grep -h "SIGHT" after50/sight78/log.txt | cut -c1-200 | tail -60; date
