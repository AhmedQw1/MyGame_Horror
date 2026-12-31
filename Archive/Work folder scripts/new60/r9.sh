cd "C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad"; export GAME="$PWD/game86"; (LEVEL=0 bash new60/night.sh n60k 1 2,3 8761 & LEVEL=0 bash new60/night.sh n60l 1 6,7 8763 & LEVEL=1 bash new60/night.sh n60m 1 1,8,7 8765 & wait) | cut -c1-190
for k in k l m; do cat run/n60$k/steps_*.txt; done | awk -F'\t' '$8!=""' | cut -c1-200 | sort -u | head
