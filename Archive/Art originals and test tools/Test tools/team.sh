#!/bin/bash
# team.sh <name> <players> [args]: one night with a host and friends, all on this computer
S="C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad"; cd "$S"; n=$1; k=$2; shift 2; rm -rf shots/$n; mkdir -p shots/$n
for ((i=0;i<k;i++)); do m=client; [ $i = 0 ] && m=host; timeout 1500 game/MonsterSuit.exe -screen-fullscreen 0 -screen-width 960 -screen-height 540 -logFile "$S/run/${n}_$i.log" -msauto $m -msplayers $k -mspreset 0 -msfps 30 -mslimit ${T:-1400} -msshots "$S/shots/$n" "$@" >/dev/null 2>&1 & done; wait; date
for ((i=0;i<k;i++)); do echo "== $i"; grep -E "^\[Test\]|Exception|^  at MonsterSuit" run/${n}_$i.log | grep -v "Entities\|HUSH\| at (.* doing " | cut -c1-260 | uniq | head -${EACH:-45}; grep -o "fps [0-9]*" run/${n}_$i.log | sort | uniq -c | sort -rn | head -3; done
