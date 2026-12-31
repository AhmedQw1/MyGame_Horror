#!/bin/bash
# par.sh a b c: these scenes at the same time
cd "$(dirname "$0")"; export EXE="${EXE:-C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/game87/MonsterSuit.exe}"; for n in "$@"; do node crew.mjs $n > r_$n.txt 2>&1 & done; wait; for n in "$@"; do grep -hE "FAILED|ERROR|RESULT" r_$n.txt | cut -c1-420; done
