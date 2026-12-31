#!/bin/bash
# deliver.sh: keeps a full copy of the version in the real project, then brings over what changed. Test helpers stay out.
set -e
P="C:/Users/build/My project"; S="C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad"; A="$P/Assets/MonsterSuit"; K="$P/Builds/Backup before placement update 2026-12-23"
[ -e "$K" ] && { echo "backup is there already, stopping"; exit 1; }
cmp "$P/Builds/Backup scene 2026-12-23/Map01_CostumeWorks.unity" "$A/Scenes/Map01_CostumeWorks.unity" || { echo "the scene was changed by hand, stopping"; exit 1; }
mkdir -p "$K"; cp -r "$A" "$K/MonsterSuit"; cp "$P/ProjectSettings/TagManager.asset" "$K/"; echo "backup $(du -sm "$K" | cut -f1) MB"
cd "$S/proj/Assets/MonsterSuit"; n=0
while IFS= read -r f; do
  case "$f" in ./Editor/Check.cs*|./Editor/Levels.cs*|./Editor/HandLook.cs*|./Editor/Where.cs*|./Editor/Near.cs*) continue;; esac
  if ! cmp -s "$f" "$A/$f"; then mkdir -p "$A/$(dirname "$f")"; cp "$f" "$A/$f"; n=$((n+1)); fi
done < <(find . -type f)
echo "$n files brought over"
mkdir -p "$K/old character pictures"; for f in "$A"/Art/Characters/Person_[0-9]*; do case "$(basename "$f")" in Person_[0-9]*_color.*) mv "$f" "$K/old character pictures/";; esac; done
cp -n "$S/art2/person.py" "$S/art2/person_gear.py" "$S/art2/person_bake.py" "$P/ArtSource/Costume Works/"; mkdir -p "$P/ArtSource/Costume Works/person_tex"; cp -n "$S/art2/person_tex/p.html" "$S/art2/person_tex/p.png" "$P/ArtSource/Costume Works/person_tex/"
diff -rq "$S/proj/Assets/MonsterSuit" "$A" || true
