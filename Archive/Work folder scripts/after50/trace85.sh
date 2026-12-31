#!/bin/bash
# waits for the night with four, makes a development build and writes down the graphics states without a window
S="C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad"; cd "$S"; for i in $(seq 1 90); do [ -s run/a4.txt ] && break; sleep 5; done; cat run/a4.txt | cut -c1-250
date +%T; node tostage.mjs | tail -1; bash unity.sh Interface.Export edev85 -dev 1 -out "$S/gamedev/MonsterSuit.exe" | tail -2 | cut -c1-160; date +%T
mkdir -p trace85; one(){ q=$1; k=$2; case $k in speed) a="-msspeed $S/trace85/speed$q -mspresets $q"; t=200;; fun) a="-msfun 1 -mspreset $q -msshots $S/trace85/fun$q"; t=400;; road) a="-msauto solo -msarrive only -mspreset $q -msshots $S/trace85/road$q"; t=160;; esac; timeout $t gamedev/MonsterSuit.exe -batchmode -msdraw 1 -logFile trace85/$k$q.txt -mstrace "$S/trace85/$k$q.graphicsstate" $a -msid tr$q$k -msport 78${q}$3 -mslanport 478${q}$3 -msres 1280x720 >/dev/null 2>&1; echo "$k$q exit $? $(grep -hE 'raphics state|ARRIVED|FUN END' trace85/$k$q.txt | tail -2 | cut -c1-140 | paste -sd'|')"; }
for q in 0 1 2; do one $q road 1 & done; wait; date +%T; ls -la trace85/*.graphicsstate | awk '{print $5,$9}'
