#!/bin/bash
S="C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad"; cd "$S"; 
export GAME="$S/gamen"; bash nights.sh k3 1 0,4,8,9 8300 > after27/k3.txt 2>&1 & bash nightsh.sh k4 4 1,3,6,7 8302 > after27/k4.txt 2>&1 & wait; cat after27/k3.txt after27/k4.txt; date
