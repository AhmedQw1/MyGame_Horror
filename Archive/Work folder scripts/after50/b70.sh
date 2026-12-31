#!/bin/bash
# map and game without the bounced light, to look at the outside quickly
S="C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad"; cd "$S"; n=$1
date; bash unity.sh Factory.Build b$n | tail -14 | cut -c1-600; date
bash unity.sh Interface.Export e$n -out "$S/game70/MonsterSuit.exe" | tail -4 | cut -c1-300; date
bash unity.sh Factory.Survey sv$n -out "$S/after50/views$n.txt" | tail -4 | cut -c1-900; cp "proj/Library/Check of the Costume Works.txt" after50/check_b$n.txt; date
