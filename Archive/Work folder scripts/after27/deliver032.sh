# waits until ahmed has closed Unity on this project (at most 3 hours), then moves the folder from 0.3.1 to 0.3.2. Never stops Unity, never overwrites changed files.
P="C:/Users/build/My project"; cd "$P" || exit 1
open() { [ -e Temp/UnityLockfile ] && tasklist //FI "IMAGENAME eq Unity.exe" //NH 2>/dev/null | grep -qi "unity.exe"; }
for i in $(seq 1 2160); do open || break; sleep 5; done
if open; then echo "Unity is still open after 3 hours, nothing changed"; exit 2; fi
sleep 6; if open; then echo "Unity was opened again, nothing changed"; exit 3; fi
echo "closed at $(date +%H:%M:%S)"; git status --short > "C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/after27/before032.txt"
git merge --ff-only 980d5e6 2>&1 | tail -3; git log -1 --format='%h %s'; git branch --show-current
echo "--- own changes before / after"; wc -l < "C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/after27/before032.txt"; git status --short | wc -l; git status --short
grep -n "bundleVersion:" ProjectSettings/ProjectSettings.asset; git show HEAD:Assets/MonsterSuit/Audio/cue.wav | sed -n 2p | cut -c1-28; sha256sum Assets/MonsterSuit/Audio/cue.wav | cut -c1-10
