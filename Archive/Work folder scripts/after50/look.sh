#!/bin/bash
# look.sh <out folder> <build 0|1> <names,comma or all> [level]: pictures of the outside from the editor, without making a game
S="C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad"; cd "$S"; o=$1; date +%T
[ "$2" = 1 ] && { node tostage.mjs | tail -1; bash unity.sh Factory.Build bl | grep -v "far forest\|end of the street" | cut -c1-260 | tail -12; date +%T; }
L=$(tr -d '\r' < out50/spots.txt | tr ';' '\n' | grep -v dummy); [ "$3" != all ] && L=$(echo "$L" | grep -E "^($(echo $3 | tr ',' '|')),"); cat after50/more_spots.txt 2>/dev/null | { [ "$3" = all ] && cat || grep -E "^($(echo $3 | tr ',' '|')),"; } > after50/_m.txt
L=$(printf "%s\n%s" "$L" "$(cat after50/_m.txt)" | grep , | sed 's/^/out_/' | paste -sd';'); mkdir -p "$o"; WIDE=400 bash unity.sh Factory.Shots shl -shotdir "$S/$o" -power off -level ${4:-2} -look "$L" | tail -6; ls "$o" | wc -l; date +%T
