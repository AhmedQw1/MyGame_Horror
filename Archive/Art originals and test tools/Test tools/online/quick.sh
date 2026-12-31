#!/bin/bash
# quick.sh [editor]: checks the scripts with Unity's own compiler in a few seconds, without starting Unity.
S="C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad"; cd "$S/proj"; D="/c/Program Files/Unity/Hub/Editor/6000.7.1f1/Editor/Data/DotNetSdk"; B=Library/Bee/artifacts/1900b0aE.dag; mkdir -p "$S/qc"
one() { { grep -v '\.cs"\?$' "$B/$1.rsp" | grep -v '^-out\|^-refout\|^-analyzer\|^-additionalfile\|^"Assets' | sed "s#$B/Assembly-CSharp.ref.dll#$S/qc/Assembly-CSharp.dll#"; echo "-out:\"$S/qc/$1.dll\""; find Assets -name '*.cs' $2 | sed 's/.*/"&"/'; } > "$S/qc/$1.rsp"; "$D/dotnet.exe" "$D/sdk/10.0.303/Roslyn/bincore/csc.dll" -nologo -noconfig "@$S/qc/$1.rsp" 2>&1 | grep -E "error|warning CS(0168|0219|0414|0169|0649|0618)" | sort -u | cut -c1-300; }
one Assembly-CSharp "-not -path */Editor/*"; [ "$1" = editor ] && one Assembly-CSharp-Editor "-path */Editor/*"; echo checked
