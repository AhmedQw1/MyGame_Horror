#!/bin/bash
# fun.sh <folder>   pictures of hats, dancer, events, show, bus stop and the lost night from the built game
cd "C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad"; mkdir -p $1
timeout 330 game/MonsterSuit.exe -logFile $1/log.txt -msfun 1 -msshots "$PWD/$1" -mspreset 2 -msid fun -msport 7823 -mslanport 7824 -screen-fullscreen 0 -screen-width 1600 -screen-height 900 >/dev/null 2>&1; grep -E "^\[Test\]|Exception:|nonsense" $1/log.txt | cut -c1-150 | tail -30; ls $1/*.png | wc -l
