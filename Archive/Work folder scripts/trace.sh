#!/bin/bash
# trace.sh: plays the picture tour, the frame rate tour and the drive with -mstrace and collects every graphics state the game used, one file per quality level
S="C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad"; cd "$S"; mkdir -p trace
for q in ${1:-0 1 2}; do
timeout 200 game/MonsterSuit.exe -logFile trace/speed$q.txt -mstrace "$S/trace/speed$q.graphicsstate" -msspeed "$S/trace" -mspresets $q -msid tr$q -msport 7841 -mslanport 7842 -screen-fullscreen 0 -screen-width 1280 -screen-height 720 >/dev/null 2>&1
timeout 330 game/MonsterSuit.exe -logFile trace/fun$q.txt -mstrace "$S/trace/fun$q.graphicsstate" -msfun 1 -mspreset $q -msshots "$S/trace/p$q" -msid tr$q -msport 7841 -mslanport 7842 -screen-fullscreen 0 -screen-width 1280 -screen-height 720 >/dev/null 2>&1
timeout 150 game/MonsterSuit.exe -logFile trace/road$q.txt -mstrace "$S/trace/road$q.graphicsstate" -msauto solo -msarrive only -mspreset $q -msshots "$S/trace/r$q" -msid tr$q -msport 7841 -mslanport 7842 -screen-fullscreen 0 -screen-width 1280 -screen-height 720 >/dev/null 2>&1
grep -hE "graphics states|HITCH|ARRIVED" trace/speed$q.txt trace/fun$q.txt trace/road$q.txt | cut -c1-160; done; ls -la trace/*.graphicsstate | cut -c30-120
