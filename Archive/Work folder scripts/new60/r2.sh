S="C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad"; cd "$S"; bash new60/round.sh
G="$S/game86/MonsterSuit.exe"; rm -rf new60/m2; timeout 330 "$G" -batchmode -logFile "$S/new60/m2.log" -msmenu "$S/new60/m2" -mspics 1 -mspreset 1 -msres 1366x768 -screen-width 1366 -screen-height 768 -msport 8601 -mslanport 48601 -msid na -mstext 1 -mshints 0 -mspad 1 >/dev/null 2>&1
M=new60/m2; bash out50/g.sh new60/d1.png 900 $M/{lesson1,lesson_order,lesson_suit,board_order2,he_checks,show_call,escape_goal,hook,merry_teeth,how}.jpg; rm -rf edge[0-9]*
(cd ct; EXE="$G" node crew.mjs clear) | tail -30 | cut -c1-300
