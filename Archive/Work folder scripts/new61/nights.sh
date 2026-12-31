#!/bin/bash
# nights.sh <game folder> <tag> [more]: one night each with 1, 2 and 4 players on Normal and 1 player on Hard, at the same time
cd "C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad"; export GAME="$PWD/$1"; t=$2; b=$3; shift 3
(LEVEL=1 bash new60/night.sh ${t}1 1 1,8,7 ${b}1 "$@" & LEVEL=1 bash new60/night.sh ${t}2 2 4,6,9,1 ${b}3 "$@" & LEVEL=1 bash new60/night.sh ${t}4 4 2,3,5,8 ${b}5 "$@" & LEVEL=2 bash new60/night.sh ${t}h 1 0,1,2,3 ${b}7 "$@" & wait) | cut -c1-230
