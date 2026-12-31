# pics.sh <game folder> <tag> <list> <on|off> <port> [args]: pictures of a list of places, without a window
S="C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad"; cd "$S"; g=$1; t=$2; l=$3; p=$4; o=$5; shift 5
timeout 240 "$g/MonsterSuit.exe" -batchmode -logFile "$S/after24/$t.log" -msscout "$S/after24/$t" -msmode see -mspower $p -msrooms None -lookfile "$S/after24/$l.txt" -msres 1280x720 -mspreset 2 -msport $o -mslanport $((o*4)) -msid "$t" "$@" >/dev/null 2>&1; echo "$t $(ls after24/$t | wc -l) pictures, $(grep -a -c Exception after24/$t.log) errors"
