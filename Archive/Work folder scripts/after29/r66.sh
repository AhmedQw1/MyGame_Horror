S="C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad"; cd "$S"; G=${1:-game66}; t=${2:-m}; mkdir -p after29/$t/menu; export GAME="$S/$G"
menu() { timeout 100 $G/MonsterSuit.exe -batchmode -logFile "$S/after29/$t/menu.log" -msmenu "$S/after29/$t/menu" -mshush 1 -msres 640x360 -msid mm1 -msport 7841 -mslanport 47841 -mspreset 2 >/dev/null 2>&1; grep -h "\[Test\].*\(APRON\|FAIL\)\|^[A-Za-z.]*Exception" "$S/after29/$t/menu.log" | cut -c1-240; }
(bash after27/ap.sh "$S/$G" ${t} 7821 > after29/$t/ap.txt 2>&1) & (T=400 bash after28/odd.sh $G ../after29/$t 8661 Costume,Sew,Lamp,Stage,Still,Drag,Chase -msseed 91 > after29/$t/odd.txt 2>&1) & wait
sed -n '/== new/,/== old/p;/== low/,$p' after29/$t/ap.txt | sed 's/, swings.*//' ; grep -v ": good$" after29/$t/odd.txt | cut -c1-330
