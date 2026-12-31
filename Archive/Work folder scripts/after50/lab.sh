#!/bin/bash
# lab.sh <out folder> <names,comma> [level]: makes only the outside again and takes pictures of it
S="C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad"; cd "$S"; o=$1; date +%T; node tostage.mjs | tail -1
L=$( (tr -d '\r' < out50/spots.txt | tr ';' '\n' | grep -v dummy; echo; cat after50/more_spots.txt) | grep , | grep -E "^($(echo $2 | tr ',' '|'))," | sed 's/^/out_/' | paste -sd';'); mkdir -p "$o"
LINES_MAX=14 bash unity.sh Factory.Shots lab -outside 1 -shotdir "$S/$o" -power off -level ${3:-2} -look "$L"; ls "$o" | wc -l; date +%T
