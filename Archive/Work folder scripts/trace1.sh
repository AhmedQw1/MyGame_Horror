#!/bin/bash
# trace1.sh <preset> <speed|fun|road|rooms>: one recording of graphics states
S="C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad"; cd "$S"; q=$1; k=$2; mkdir -p trace/$k$q
case $k in speed) a="-msspeed $S/trace/speed$q -mspresets $q"; t=200;; fun) a="-msfun 1 -mspreset $q -msshots $S/trace/fun$q"; t=400;; road) a="-msauto solo -msarrive only -mspreset $q -msshots $S/trace/road$q"; t=160;; esac
timeout $t gamedev/MonsterSuit.exe -logFile trace/$k$q.txt -mstrace "$S/trace/$k$q.graphicsstate" $a -msid tr$q$k -msport 78$q$((RANDOM%10)) -mslanport 478$q$((RANDOM%10)) -screen-fullscreen 0 -screen-width 1280 -screen-height 720 >/dev/null 2>&1
grep -hE "raphics state|HITCH|ARRIVED|PRESET|FUN END" trace/$k$q.txt | cut -c1-170 | tail -25; ls -la trace/$k$q.graphicsstate 2>&1 | cut -c30-140
