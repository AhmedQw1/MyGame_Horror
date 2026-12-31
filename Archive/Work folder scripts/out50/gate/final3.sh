B="/c/Program Files/Blender Foundation/Blender 5.3/blender.exe"
one(){ "$B" -b --factory-startup -P $1 -- $2 1440x810 40 > $3.log 2>&1; grep -E "Error|line [0-9]+|DONE" $3.log | grep -v HIP; }
(for g in 1 2 3; do one tunnel3.py "$g car,near" wt$g; done) & (for g in 2 3 1; do one old_gates3.py "$g 0 car,right" wg$g; done) & wait
