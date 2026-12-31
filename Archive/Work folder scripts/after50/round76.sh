S="C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad"; cd "$S"; date
node tostage.mjs; bash unity.sh Interface.Export e76 -out "$S/game75/MonsterSuit.exe" | tail -1 | cut -c1-200; date
cp "$S/game75/MonsterSuit_Data/Managed/Assembly-CSharp.dll" "$S/game66b/MonsterSuit_Data/Managed/Assembly-CSharp.dll"
rm -rf after50/d75; eval "$(grep '^mkdir -p after50/d' after50/full.sh | sed 's/\$n/75/g; s/{n}/75/g')"
bash after50/ab.sh game66b game75 > after50/ab3.txt 2>&1; echo "ab done"; date
