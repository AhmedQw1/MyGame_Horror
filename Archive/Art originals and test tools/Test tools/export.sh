#!/bin/bash
# export the test game: export.sh <log name>
cd "C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad"; time ./unity.sh Interface.Export $1 $2 -out "C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/game/MonsterSuit.exe" 2>&1 | grep -v " kb" | grep -v "^Starting\|WorkingDir" | cut -c1-260
