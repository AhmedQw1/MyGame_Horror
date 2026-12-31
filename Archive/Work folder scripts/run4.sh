#!/bin/bash
# Runs four hidden copies of the test game on this computer and prints their logs.
B="C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/proj/Builds/GrayTest/MonsterSuitGrayTest.exe"
O="C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/run"
rm -rf "$O"; mkdir -p "$O"
"$B" -batchmode -mstest host -msport 7790 -msshots "$O/shots0" -logFile "$O/p0.log" >/dev/null 2>&1 &
for i in 1 2 3; do
  G="-nographics"; G=""
  sleep 1.5
  "$B" -batchmode $G -mstest client -msport 7790 -msshots "$O/shots$i" -logFile "$O/p$i.log" >/dev/null 2>&1 &
done
wait
for i in 0 1 2 3; do
  echo "== copy $i"
  grep -E "\[MSTEST\]|\[MonsterSuit\]|Exception|error CS" "$O/p$i.log" | grep -v "t=\|LogException" | cut -c1-200 | head -40
done
exit 0
echo "== positions, host then client 3"
grep "t=" "$O/p0.log" | awk 'NR%6==0' | cut -c1-230
echo; grep "t=" "$O/p3.log" | awk 'NR%6==0' | cut -c1-230
ls "$O"/shots*
