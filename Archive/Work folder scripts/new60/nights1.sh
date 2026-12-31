S="C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad"; cd "$S"; export GAME="$S/game86"
rm -rf run/n60*; (LEVEL=2 bash new60/night.sh n60a 1 0,1,2,3 8711 & LEVEL=2 bash new60/night.sh n60b 1 4,5,6,7 8713 & LEVEL=0 bash new60/night.sh n60c 1 8,9 8715 & wait)
