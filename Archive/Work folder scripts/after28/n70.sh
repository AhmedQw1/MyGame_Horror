S="C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad"; cd "$S"; export GAME="$S/game60"; date
bash nights.sh q1 1 0,4,8,9 8700 > after28/q1.txt 2>&1 & bash nightsh.sh q2 2 1,2,7 8702 > after28/q2.txt 2>&1 & wait; cat after28/q1.txt after28/q2.txt; date
bash nightsh.sh q4 4 1,3,6 8706 > after28/q4.txt 2>&1; cat after28/q4.txt; date
for n in q1 q2 q4; do echo "$n: $(grep -h "he does\|somewhere else" run/$n/0.log | sed 's/.*he does //;s/ at (.*//;s/.*else.*/(elsewhere)/' | tr '\n' ' ')"; done
for n in q2 q4; do echo "same moments in $n"; node after28/same.mjs run/$n; done
