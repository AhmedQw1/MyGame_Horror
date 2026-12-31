S="C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad"; cd "$S"; O=$(ls /c/Users/build/AppData/Local/Temp/claude/9519414f725d5b3e/*/tasks/bn7iljss2.output)
for i in $(seq 1 90); do grep -aqE "RESULT whole4|exited with code" "$O" && break; sleep 10; done; sleep 5; grep -aE "whole4|ENDING" "$O" | cut -c1-200
bash new60/round.sh; EXE="$S/game86/MonsterSuit.exe"; export EXE; [ -f "$EXE" ] || exit 1
( (cd ct; node crew.mjs skipped) | grep -E "RESULT|FAIL|BAD|Exception"; grep -h WORDS crew/skipped/*.log | sed 's/\[Test\]//' | cut -c1-420 ) > new60/o1.txt 2>&1 &
( L=$(ls run/n60?/sheets_*.txt | sed "s#^#$S/#" | paste -sd';'); rm -rf new60/sh; timeout 900 "$EXE" -batchmode -logFile "$S/new60/sh.log" -msscout "$S/new60/sh" -msmode sheet -mssheets "$L" -mspreset 1 -msport 8602 -mslanport 48602 -msid nt >/dev/null 2>&1; grep -h "SHEET" new60/sh.log | cut -c1-220 | sort | uniq -c | sort -rn | head -14 ) > new60/o2.txt 2>&1 &
( bash unity.sh Factory.Survey sv86 -out "$S/after50/views86.txt" | tail -1 | cut -c1-200; head -1 "proj/Library/Check of the Costume Works.txt" ) > new60/o3.txt 2>&1 &
wait; cat new60/o1.txt new60/o2.txt new60/o3.txt
bash new60/ab.sh game85 game86 ab86 2>&1 | grep VIEW -B1 | grep -v "^--" | awk '/preset/{g=$2;q=$4;next}/VIEW/{k=q" "$4" "g;s[k]+=$NF;n[k]++}END{for(k in s)print k,s[k]/n[k]}' | sort
bash after50/drive84.sh game85 game86 after50/drive86
echo "ready $(date +%T)"
