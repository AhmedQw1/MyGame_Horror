# sheets_in.sh <folder with all/> : contact sheets of the rooms only, lights on and off, six at a time
cd "C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad"; D=$1; mkdir -p $D/sheets; n=0
sed -n 3p after18/sheets.sh | tr '"' '\n' | grep "^a" > $D/groups.txt
while read -r name list; do for s in on off; do bash sheet.sh $D/sheets/$name$s.png 3 $D/all $s $list >/dev/null 2>&1 & n=$((n+1)); [ $((n%6)) = 0 ] && wait; done; done < $D/groups.txt; wait; ls $D/sheets | wc -l
