S="C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad"; cd "$S"; bash new60/round.sh
G="$S/game86/MonsterSuit.exe"; export GAME="$S/game86"; M=new60/m2; rm -rf $M; timeout 330 "$G" -batchmode -logFile "$S/new60/m2.log" -msmenu "$S/$M" -mspics 1 -mspreset 1 -msres 1366x768 -screen-width 1366 -screen-height 768 -msport 8601 -mslanport 48601 -msid na -mstext 1 -mspad 1 >/dev/null 2>&1
bash out50/g.sh new60/d1.png 900 $M/{merry_teeth,escape_goal,torch,board_escape,friend_caught,five_o_clock}.jpg; rm -rf edge[0-9]*
export EXE="$G"; bash ct/many.sh clear late 2>&1 | grep -E "RESULT|same as|FAIL|BAD|Exception"
rm -rf run/n60d run/n60e; LEVEL=1 bash new60/night.sh n60d 2 4,6,9,1 8731; LEVEL=1 bash new60/night.sh n60e 4 2,3,5,8 8741
bash ct/many.sh late2 hunted cut path 2>&1 | grep -E "RESULT|FAIL|BAD|Exception"
(cd ct; node crew.mjs whole4) | grep -E "RESULT|FAIL|BAD|Exception|ENDING"; date +%T
