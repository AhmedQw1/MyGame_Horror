cd "C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad"; A="$PWD/proj/Assets/MonsterSuit/Art/Surfaces"
( for n in bear rabbit pig cat; do bash art3/go.sh h_$n heads.py "$A" "$PWD/art3/out" $n; done ) & ( for n in duck clown frog wolf; do bash art3/go.sh h_$n heads.py "$A" "$PWD/art3/out" $n; done ) & wait
bash art3/go.sh pic look.py "$PWD/art3/heads.png" 0 $(for k in 0 1 2 3 4 5 6 7; do echo "$PWD/art3/out/Mascot_$k.blend"; done); echo pictures done
