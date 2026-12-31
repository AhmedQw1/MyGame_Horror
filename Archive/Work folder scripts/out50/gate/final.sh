B="/c/Program Files/Blender Foundation/Blender 5.3/blender.exe"
for g in 1 2 3; do "$B" -b --factory-startup -P tunnel.py -- $g car,near,side 1440x810 48 > fT$g.log 2>&1; done
for g in 2 3 1; do "$B" -b --factory-startup -P old_gates.py -- $g 0 car,left,right 1440x810 48 > fG$g.log 2>&1; "$B" -b --factory-startup -P old_gates.py -- $g 76 door 1440x810 48 > fO$g.log 2>&1; done
grep -hE "Error|line [0-9]+|DONE" fT?.log fG?.log fO?.log | grep -v HIP
