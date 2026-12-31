#!/bin/bash
# night.sh <n>: one automatic night, alone. Extra arguments go to the game.
cd "C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad"; n=$1; shift; rm -rf shots/$n; LIMIT=2400 ./play.sh $n -msauto solo -mslimit 2200 -msshots "$(pwd -W)/shots/$n" "$@" >/dev/null; date; grep -E "^\[Test\]|Exception|^  at MonsterSuit" run/$n.log | grep -v " at (.* doing " | cut -c1-330 | tail -60; grep -c " doing " run/$n.log; grep -o "fps [0-9]*" run/$n.log | sort | uniq -c | sort -rn | head -5
