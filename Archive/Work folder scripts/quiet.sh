#!/bin/bash
# quiet.sh: waits until nobody has used the PC for five minutes and no game is open, then measures. Each part is repeated until it went through undisturbed.
S="C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad"; cd "$S"; end=$((SECONDS+14000))
part(){ n=$1; lim=$2; shift 2; while [ $SECONDS -lt $end ]; do if [ "$(bash idle.sh)" -ge 300 ] && ! tasklist //FI "IMAGENAME eq MonsterSuit.exe" | grep -q MonsterSuit; then r=$(bash polite.sh "sp3/$n.txt" $lim "$@"); echo "$n: $r"; case "$r" in finished*) return;; esac; fi; sleep 60; done; echo "$n: no quiet moment"; }
for q in 2 1 0; do part speed$q 150 -msspeed "$S/sp3/speed$q" -mspresets $q -msid sp$q -msport 7831 -mslanport 47831; done
for q in 2 1; do part road$q 170 -msauto solo -msarrive only -mspreset $q -msshots "$S/sp3/road$q" -msid rd$q -msport 7832 -mslanport 47832; done
part sight 400 -mssight "$S/sp3/sight" -mspreset 2 -msid sg -msport 7833 -mslanport 47833
grep -hE "PRESET|TRIP Road|ARRIVED|HITCH" sp3/speed?.txt sp3/road?.txt | cut -c1-700; grep -hE "SIGHT" sp3/sight.txt | cut -c1-140 | sort -k5 | tail -20
