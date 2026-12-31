#!/bin/bash
# the grounds, the yard and the road with the test game that has the bounced light
S="C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad"; cd "$S"; export GAME=${1:-gamex}; T=${2:-x}
bash try.sh ${T}1 8021 off "p1,-7.6,1.6,-22.4,0,75;p2,-26.5,1.6,-24,2,150;p3,-25.6,1.7,-22.5,-8,75;p4,-23.0,1.6,16.5,0,60;p2b,8,1.6,-24,0,230;y1,-4,1.6,-34.5,0,250;y2,-20,1.6,-34.5,-2,40;y3,-16,1.7,-41,0,340;s1,-9,1.7,-41,0,180;s4,-9,1.7,-47,0,180;e1,-3,1.65,-44,0,90;e4,-6,1.65,-41,0,120;e5,-17,1.65,-44,0,270;e9,-9,1.7,-56,0,0;c2,-5.5,1.2,-58,8,30;q1,-30,1.65,-30,0,180;q3,-30,1.65,-20,0,150;q6,45.5,1.6,46.5,-8,146" &
bash try.sh ${T}2 8022 off "" -msrooms Yard,Scrap,Floats &
bash try.sh ${T}3 8023 off "" -msrooms Road &
wait
