#!/bin/bash
# pictures of every room and everything outside with one game folder:  run20.sh <game folder> <out folder> <tag for the outside>
S="C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad"; cd "$S"; G=$1; O=$2; T=$3
bash pics.sh $G $O off,on "Hall,Break,Clock,Wash,Store,Fitting,Dye" "Boiler,Pattern,Dock,Office,Records,Entry,Theater" "Stage,Backstage,Foyer,Heads,Laundry,Film,Booth" "Machines,Hidden,Cellar,Throat,Cloak,Yard" > $O.txt 2>&1
bash after19/out.sh $G $T >> $O.txt 2>&1; bash sheets_in.sh $O >> $O.txt 2>&1; date >> $O.txt; tail -3 $O.txt
