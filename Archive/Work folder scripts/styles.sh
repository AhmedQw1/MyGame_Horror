#!/bin/bash
# styles.sh <folder> <styles…>   pictures of every style from the built game (-1 = none)
cd "C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad"; o=$1; shift; V="Hall_m0,0,1.75,0,2,0;Fitting_w0,7.00,1.7,9.60,4,0;Clock_w90,-21.40,1.7,1.00,4,90;Dock_m0,-9,1.75,-15,2,0;out_gate,-11.5,1.7,-52,-4,6;out_street,-6.5,1.7,-80,-2,-3;player;hush"
for s in "$@"; do mkdir -p $o/s$s; timeout 260 game/MonsterSuit.exe -logFile $o/s$s/log.txt -msviews "$V" -msshots "$PWD/$o/s$s" -mspower ${PW:-off,on} -mspreset 2 -msstyle $s -msid sty$s -msport 7821 -mslanport 7822 -screen-fullscreen 0 -screen-width 1600 -screen-height 900 >/dev/null 2>&1; grep "VIEW\|FAIL\|he is\|Exception" $o/s$s/log.txt | cut -c1-140 | tr '\n' ';'; echo; done
