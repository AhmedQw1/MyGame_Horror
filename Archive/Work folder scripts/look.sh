#!/bin/bash
# look.sh <n>: build, bake and take pictures into shots/<n>
S="C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad"; cd "$S"
time ./unity.sh Factory.Build b$1; time ./unity.sh Factory.Bake k$1; time ./unity.sh Factory.Shots s$1 -shotdir "$S/shots/$1"
