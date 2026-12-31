S="C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad"; cd "$S"
node tostage.mjs; bash after50/full.sh 75
bash after50/pics.sh game75 after50/after_spots out50/spots.txt 7913 2 0
rm -rf "$S/game66b"; cp -r "$S/game66" "$S/game66b"; cp "$S/game75/MonsterSuit_Data/Managed/Assembly-CSharp.dll" "$S/game66b/MonsterSuit_Data/Managed/Assembly-CSharp.dll"
bash after50/ab.sh game66b game75 > after50/ab2.txt 2>&1; echo "ab done"; date
