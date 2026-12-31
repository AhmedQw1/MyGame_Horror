#!/bin/bash
# trace_more.sh: fun tour and drive on every quality level with the development build, one after the other
cd "C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad"
for q in 2 1 0; do for k in road fun; do echo "== $k $q"; bash trace1.sh $q $k | grep -E "wrote|ARRIVED|FUN END|graphicsstate" | cut -c1-140; done; done
