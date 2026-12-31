S="C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad"; cd "$S"; date
f() { T=420 PRE=2 bash after28/odd.sh game62 film2 $1 $2 -mspics 1 -msrate 60 -mshigh 540 -msseed $3 > after28/film2_$1.txt; }
f 8901 Still,Tilt,Listen,Sideways,Tiny 7 & f 8902 Drag,Freeze,Stage,Lamp 9 & f 8903 Watch,Costume,Sew 8 & wait; cat after28/film2_*.txt | grep -v ": good$" | cut -c1-260; date; for i in 1 2; do :; done
bash after28/strip.sh after28/film2/pics after28/ga.png 0 Still Still1 Tilt Tilt1 Listen Listen1 Sideways Sideways1 Tiny Tiny1 Drag Drag1; bash after28/strip.sh after28/film2/pics after28/gb.png 0 Freeze Freeze1 Watch Watch1 Watch2 Watch3 Costume Costume1 Costume2 Stage1 Lamp Lamp1 Sew Sew1
