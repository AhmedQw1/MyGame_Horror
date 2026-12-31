#!/bin/bash
# new models, photos and code into the project, then a code-only test game (the map stays as it is)
S="C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad"; cd "$S"; A=proj/Assets/MonsterSuit; mkdir -p "$A/../../ArtSource/Costume Works"
cp art3/seat/Seat.fbx art3/seat/Seat_side.fbx art3/coat/Coat_long.fbx art3/coat/Coat_belt.fbx "$A/Art/Props/"; node new/clean.mjs "$A/Art/Props/Seat.fbx" "$A/Art/Props/Seat_side.fbx" "$A/Art/Props/Coat_long.fbx" "$A/Art/Props/Coat_belt.fbx"; for t in color normal arm height; do cp tex2/planks/old_planks_02_$t.jpg "$A/Art/Surfaces/"; done
cp art3/seat.py art3/coat.py "$(ls -d proj/ArtSource/Costume\ Works)/"; node tostage.mjs | tail -2; date
