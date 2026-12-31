# sheets.sh <folder> <out> <cols> <names...>
S="C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad"; D=$1; O=$2; C=$3; shift 3; F=(); for n in "$@"; do for f in $D/$n*.png; do [ -f "$f" ] && F+=("$f"); done; done
"/c/Program Files/Blender Foundation/Blender 5.3/blender.exe" -b --factory-startup --python "$S/art/sheet.py" -- "$O" $C "${F[@]}" 2>&1 | grep -iE "error|Trace"
