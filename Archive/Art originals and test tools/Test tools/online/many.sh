#!/bin/bash
# many.sh a b c: runs these cases at the same time, prints them one after another
cd "C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/ct"; for n in "$@"; do node crew.mjs $n > ../crew_$n.txt 2>&1 & done
( for i in 1 2 3 4 5 6 7 8 9 10 11 12; do sleep 6; node -e "process.stdout.write((require('os').freemem()/2**30).toFixed(1)+' ')"; done; echo free GB ) & wait
for n in "$@"; do cat ../crew_$n.txt; done
