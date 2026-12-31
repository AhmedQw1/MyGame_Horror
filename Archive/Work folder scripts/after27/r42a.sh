#!/bin/bash
S="C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad"; cd "$S"; bash after27/ex.sh 42 gamen | grep -v "Exception\|^ M\|^??"
bash after27/ap.sh gamen a4 8291 > after27/ap_a4.txt 2>&1 & bash after27/om.sh gamen o3 8298 > after27/om_o3.txt 2>&1 & wait; cat after27/ap_a4.txt after27/om_o3.txt; date
