#!/bin/bash
S="C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad"; cd "$S"; bash after27/ex.sh 41 gamem | grep -v "Exception\|^ M\|^??"
bash after27/ap.sh gamem a3 8275 > after27/ap_a3.txt 2>&1 & bash after27/om.sh gamem o2 8282 > after27/om_o2.txt 2>&1 & wait; cat after27/ap_a3.txt after27/om_o2.txt; date
export GAME="$S/gamem"; bash nights.sh k1 1 0,4,8 8284 > after27/k1.txt 2>&1 & bash nightsh.sh k2 2 1,2,7 8286 > after27/k2.txt 2>&1 & wait; cat after27/k1.txt after27/k2.txt; date
