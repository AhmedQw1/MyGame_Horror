#!/bin/bash
# views.sh <folder>   pictures of the built game from fixed places, power off and on
cd "C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad"; V="${VW:-Hall_m0,0,1.75,0,2,0;Fitting_w0,7.00,1.7,9.60,4,0;Clock_w90,-21.40,1.7,1.00,4,90;Dock_m0,-9,1.75,-15,2,0;Dye_c2,25.1,1.75,12.1,8,220.7;Office_w0,-17.00,5.7,-8.40,4,0;out_gate,-11.5,1.7,-52,-4,6;out_street,-6.5,1.7,-80,-2,-3;player;hush}"
mkdir -p $1; timeout 260 game/MonsterSuit.exe -logFile $1/log.txt -msviews "$V" -msshots "$PWD/$1" -mspower ${PW:-off,on} -mspreset 2 -msid vw -msport 7821 -mslanport 7822 -screen-fullscreen 0 -screen-width 1600 -screen-height 900 >/dev/null 2>&1; grep "FAIL\|he is\|Exception:" $1/log.txt | cut -c1-140; ls $1 | wc -l
