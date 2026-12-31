S="C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad"; cd "$S"; date; node tostage.mjs
bash after50/b70.sh ${1:-76}; date
for q in 0 2; do timeout 200 game70/MonsterSuit.exe -batchmode -msdraw 1 -mscost count -logFile "$S/after50/cost/count_game70$q.log" -msviews "$(cat out50/speedspots.txt)" -mspower off -msshots "$S/after50/cost/x" -mspreset $q -msres 1920x1080 -msid sp -msport 7831 -mslanport 47831 >/dev/null 2>&1; done
bash after50/ab4.sh game66b game70 views ab${1:-76} > after50/ab${1:-76}.txt 2>&1; date
