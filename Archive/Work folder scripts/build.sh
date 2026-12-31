#!/bin/bash
# Syncs the scripts to the copy, then builds there without the editor window.
S="C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad"
rm -rf "$S/proj/Assets/netcode-build-assets-temp" "$S/proj/Assets/netcode-build-assets-temp.meta" "$S/proj/Temp"
"/c/Program Files/Unity/Hub/Editor/6000.7.1f1/Editor/Unity.exe" -batchmode -quit -projectPath "$S/proj" -executeMethod MonsterSuit.EditorTools.GrayTestBuilder.BuildAll -logFile "$S/build.log" >/dev/null 2>&1
echo "exit $?"
grep -E "error CS|warning CS|\[MonsterSuit\]|Exception:|licens.*(fail|denied)|Aborting" "$S/build.log" | sort | uniq -c | head -20
