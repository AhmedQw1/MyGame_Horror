#!/bin/bash
# polite.sh <log> <limit> <arguments>: runs game2 full screen and closes it as soon as somebody uses the PC
S="C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad"; cd "$S"; log=$1; lim=$2; shift 2
i=$(bash idle.sh); [ "$i" -lt 60 ] && { echo "somebody is at the PC"; exit 3; }
game2/MonsterSuit.exe -logFile "$log" -screen-fullscreen 1 -screen-width 1920 -screen-height 1080 "$@" >/dev/null 2>&1 & p=$!; t=0
while kill -0 $p 2>/dev/null; do sleep 4; t=$((t+4)); n=$(bash idle.sh); if [ "$n" -lt 4 ]; then kill $p; echo "stopped, somebody is back after $t s"; exit 3; fi; [ $t -gt $lim ] && { kill $p; echo "limit"; exit 4; }; done; echo "finished after $t s"
