S="C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad"; cd "$S/proj" || exit 1
git checkout -- .vscode/settings.json ProjectSettings/QualitySettings.asset "Assets/MonsterSuit/Prefabs/Glass of industrial_wall_lamp.asset" Assets/MonsterSuit/Materials/Mascots.mat
git show HEAD:ProjectSettings/ProjectSettings.asset | sed 's/bundleVersion: 0.6.0/bundleVersion: 0.6.1/' > "$S/new61/ps.asset"; cp "$S/new61/ps.asset" ProjectSettings/ProjectSettings.asset
echo "private words in changed files:"; git ls-files -m -o --exclude-standard -z | xargs -0 grep -la "build\|privatemail"
export GIT_AUTHOR_NAME=AhmedQw1 GIT_AUTHOR_EMAIL=194433969+AhmedQw1@users.noreply.github.com GIT_COMMITTER_NAME=AhmedQw1 GIT_COMMITTER_EMAIL=194433969+AhmedQw1@users.noreply.github.com
git add -A 2>/dev/null; git diff --cached --stat | cat; git commit -qm "Monster Suit 0.6.1: repairs, less text that gives him away, he hears you run

Co-Authored-By: Claude Opus 5.6 <noreply@anthropic.com>"; git log --format='%h %an %ae %s' -1; git status --short | head -5
B="C:/Users/build/My project/Builds"; for x in "Monster Suit 0.6.1" "Source of 0.6.1" "MonsterSuitSetup-0.6.1.exe"; do [ -e "$B/$x" ] && { echo "$x exists"; exit 1; }; done
mkdir "$B/Source of 0.6.1"; cp -r Assets/MonsterSuit/Scripts Assets/MonsterSuit/Editor CHANGELOG.md README.md "$B/Source of 0.6.1/"
powershell -NoProfile -Command "robocopy '$S/game87' '$B/Monster Suit 0.6.1' /E /NFL /NDL /NJH /NJS /NP /XD MonsterSuit_BackUpThisFolder_ButDontShipItWithYourGame MonsterSuit_BurstDebugInformation_DoNotShip | Out-Null; & '$S/proj/Installer/Make installer.bat' -Game '$B/Monster Suit 0.6.1'" | tail -4 | cut -c1-200
ls -la "$B" | grep "0.6"; sha256sum "$B/MonsterSuitSetup-0.6.1.exe" | cut -c1-20; date +%T
