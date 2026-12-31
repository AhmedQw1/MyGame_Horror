B="/c/Program Files/Blender Foundation/Blender 5.3/blender.exe"
for w in A B C; do "$B" -b --factory-startup -P shots.py -- $w $@ > $w.log 2>&1 & done; wait; grep -hE "Error:|line " A.log B.log C.log | grep -v HIP| head; bash sheets.sh
