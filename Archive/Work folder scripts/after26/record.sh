#!/bin/bash
# waits until nobody has touched the PC for 5 minutes (at most 3 hours), then writes down the graphics states: three games side by side, one kind after the other. Stops between kinds when somebody comes back.
S="C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad"; cd "$S"; idle() { local i=$(bash idle.sh); echo "${i%%.*}"; }
for n in $(seq 1 180); do [ "$(idle)" -ge 300 ] && break; sleep 60; done; [ "$(idle)" -ge 300 ] || { echo "nobody left the PC"; exit 4; }
date; mkdir -p trace/new; for k in ${1:-road speed fun}; do [ "$(idle)" -ge 60 ] || { echo "somebody is back, stopped before $k"; exit 3; }; for q in 0 1 2; do rm -f trace/$k$q.graphicsstate; bash trace1.sh $q $k > trace/new/$k$q.txt 2>&1 & done; wait; date; grep -h "wrote\|ARRIVED" trace/new/$k?.txt | cut -c1-140; done; ls -la --time-style=long-iso trace/*.graphicsstate | awk '{print $5,$6,$7,$8}'
