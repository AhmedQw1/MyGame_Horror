#!/bin/bash
# quick2.sh [editor]: the same as quick.sh, but for the copy of the code in st2.
S="C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad"; cd "$S/proj"; D="/c/Program Files/Unity/Hub/Editor/6000.7.1f1/Editor/Data/DotNetSdk"; B=Library/Bee/artifacts/1900b0aE.dag; Q="$S/qc2"; mkdir -p "$Q"
one() { { grep -v '\.cs"\?$' "$B/$1.rsp" | grep -v '^-out\|^-refout\|^-analyzer\|^-additionalfile\|^"Assets' | sed "s#$B/Assembly-CSharp.ref.dll#$Q/Assembly-CSharp.dll#"; echo "-out:\"$Q/$1.dll\""; find "$S/st2/Assets" -name '*.cs' $2 | sed 's/.*/"&"/'; } > "$Q/$1.rsp"; "$D/dotnet.exe" "$D/sdk/10.0.303/Roslyn/bincore/csc.dll" -nologo -noconfig "@$Q/$1.rsp" 2>&1 | grep -E "error|warning CS(0168|0219|0169|0649)" | sed 's#.*/MonsterSuit/##' | sort -u | cut -c1-260; }
one Assembly-CSharp "-not -path */Editor/*"; [ "$1" = editor ] && one Assembly-CSharp-Editor "-path */Editor/*"; echo checked
