S="C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad"; cd "$S"; date; node tostage.mjs
bash after50/b70.sh 77; date
mkdir -p after50/sight77; timeout 900 game70/MonsterSuit.exe -batchmode -logFile "$S/after50/sight77/log.txt" -mssight "$S/after50/sight77" -mspreset 1 -msid sg -msport 7841 -mslanport 47841 >/dev/null 2>&1; grep -h "SIGHT" after50/sight77/log.txt | cut -c1-220 | tail -30; date
for q in 0 2; do timeout 200 game70/MonsterSuit.exe -batchmode -msdraw 1 -mscost count -logFile "$S/after50/cost/count_game70$q.log" -msviews "$(cat out50/speedspots.txt)" -mspower off -msshots "$S/after50/cost/x" -mspreset $q -msres 1920x1080 -msid sp -msport 7831 -mslanport 47831 >/dev/null 2>&1; done
node after50/costt70.mjs; bash after50/ab8.sh game66b game70 ab77 > after50/ab77.txt 2>&1; node after50/avg.mjs after50/ab77.txt; date
