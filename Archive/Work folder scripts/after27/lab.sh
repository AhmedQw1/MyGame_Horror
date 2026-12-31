#!/bin/bash
# lab.sh <tag> <rate> [only]: the apron bench, then one sheet of pictures
S="C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad"; cd "$S"; bash quick2.sh editor | grep error && exit 1; node tostage.mjs | tail -1; bash unity.sh ApronLab.Run $1 -out "$S/after27/$1" -rate $2 ${3:+-only $3} $5 | grep "LAB\|rror\|xception"
L=after27/$1; a=(); for n in ${4:-walk search stride chase sprint grab}; do [ -f $L/$n.jpg ] && a+=("$L/$n.jpg"); done; bash sheet.sh after27/$1.png "${a[@]}"
