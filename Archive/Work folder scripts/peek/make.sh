#!/bin/bash
# make.sh <game folder>: compile Peek.cs against the built game and hang it in
S="C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad"; cd "$S"; M="$1/MonsterSuit_Data"; D="/c/Program Files/Unity/Hub/Editor/6000.7.1f1/Editor/Data/DotNetSdk"
{ for f in "$M"/Managed/*.dll; do b=$(basename "$f"); [ "$b" = Peek.dll ] || echo "-r:\"$S/$f\""; done; echo "-target:library"; echo "-optimize"; echo "-nostdlib"; echo "-out:\"$S/$M/Managed/Peek.dll\""; echo "\"$S/peek/Peek.cs\""; } > peek/peek.rsp
"$D/dotnet.exe" "$D/sdk/10.0.303/Roslyn/bincore/csc.dll" -nologo -noconfig "@peek/peek.rsp" 2>&1 | grep -E "error" | head -10 | cut -c1-240
node -e '
const fs=require("fs"), m=process.argv[1]; let f=m+"/ScriptingAssemblies.json", a=JSON.parse(fs.readFileSync(f,"utf8")); if(!a.names.includes("Peek.dll")){a.names.push("Peek.dll"); a.types.push(16); fs.writeFileSync(f,JSON.stringify(a))}
f=m+"/RuntimeInitializeOnLoads.json"; a=JSON.parse(fs.readFileSync(f,"utf8")); if(!a.root.some(q=>q.assemblyName==="Peek")){a.root.push({assemblyName:"Peek",nameSpace:"Peeking",className:"Peek",methodName:"Begin",loadTypes:0,isUnityClass:false}); fs.writeFileSync(f,JSON.stringify(a))} console.log("hung in")' "$M"
