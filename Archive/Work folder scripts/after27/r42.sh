#!/bin/bash
S="C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad"; cd "$S"; bash after27/ex.sh 42 gamen | grep -v "Exception\|^ M\|^??"
bash after27/ap.sh gamen a4 8291 > after27/ap_a4.txt 2>&1 & bash after27/om.sh gamen o3 8298 > after27/om_o3.txt 2>&1 & wait; cat after27/ap_a4.txt after27/om_o3.txt; date
export GAME="$S/gamen"; bash nights.sh k3 1 0,4,8,9 8300 > after27/k3.txt 2>&1 & bash nightsh.sh k4 4 1,3,6,7 8302 > after27/k4.txt 2>&1 & wait; cat after27/k3.txt after27/k4.txt; date
