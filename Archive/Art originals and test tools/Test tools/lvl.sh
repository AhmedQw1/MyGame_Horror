# lvl.sh <game folder> <level>: four hidden copies play one level
S="C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad"; B="$S/$1/MonsterSuitGrayTest.exe"; O="$S/lvl$2"; rm -rf "$O"; mkdir -p "$O"
for i in 0 1 2 3; do m=client; [ $i = 0 ] && m=host; "$B" -batchmode -mstest $m -mslevel $2 -msport 779$2 -msshots "$O/s$i" -logFile "$O/p$i.log" >/dev/null 2>&1 & sleep 1.5; done; wait
for i in 0 1 2 3; do echo "== copy $i"; grep -E "^\[MSTEST\]|^\[MonsterSuit\]|Exception:" "$O/p$i.log" | grep -v "t=\|shot \|slow frame" | cut -c1-170 | uniq | head -${3:-60}; echo "slow frames: $(grep -c 'slow frame' $O/p$i.log)"; done
