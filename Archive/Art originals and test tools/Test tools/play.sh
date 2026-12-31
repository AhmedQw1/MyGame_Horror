#!/bin/bash
# play.sh <name> [arguments]: runs the exported game, stops it after LIMIT seconds, shows the test lines
S="C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad"; n=$1; shift; mkdir -p "$S/run"
timeout ${LIMIT:-240} "$S/game/MonsterSuit.exe" -screen-fullscreen 0 -screen-width ${W:-1920} -screen-height ${H:-1080} -logFile "$S/run/$n.log" "$@" >/dev/null 2>&1; echo "game exit $?"
grep -E "^\[Test\]|Exception|^Error|NullRef|^  at MonsterSuit|Shader error|not found" "$S/run/$n.log" | uniq -c | cut -c1-${CUT:-230} | head -${LINES_MAX:-70}
