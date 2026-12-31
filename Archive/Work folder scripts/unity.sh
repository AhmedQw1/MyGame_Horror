#!/bin/bash
# unity.sh <method> <log> [more arguments]: runs one editor method in the project copy without an editor window.
S="C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad"; m=$1; l=$2; shift 2
rm -rf "$S/proj/Temp"
"/c/Program Files/Unity/Hub/Editor/6000.7.1f1/Editor/Unity.exe" -batchmode -quit -projectPath "$S/proj" -executeMethod MonsterSuit.EditorTools.$m -logFile "$S/$l.log" "$@" >/dev/null 2>&1
echo "exit $?"; grep -E "error CS|\[MonsterSuit\]|Exception|^Shader error|Aborting|Out of memory" "$S/$l.log" | sort -u | cut -c1-${WIDE:-260} | head -${LINES_MAX:-30}
