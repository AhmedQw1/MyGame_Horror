S="C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad"; cd "$S/proj"
git checkout -- .vscode/settings.json ProjectSettings/QualitySettings.asset "Assets/MonsterSuit/Prefabs/Glass of industrial_wall_lamp.asset" Assets/MonsterSuit/Materials/Mascots.mat; rm -rf Assets/netcode-build-assets-temp Assets/netcode-build-assets-temp.meta
git show HEAD:ProjectSettings/ProjectSettings.asset | sed 's/bundleVersion: 0.5.0/bundleVersion: 0.6.0/' > "$S/new60/ps.asset"; diff --strip-trailing-cr "$S/new60/ps.asset" ProjectSettings/ProjectSettings.asset | head -8; cp "$S/new60/ps.asset" ProjectSettings/ProjectSettings.asset
git ls-files -m -o --exclude-standard -z | xargs -0 grep -la build
export GIT_AUTHOR_NAME=AhmedQw1 GIT_AUTHOR_EMAIL=194433969+AhmedQw1@users.noreply.github.com GIT_COMMITTER_NAME=AhmedQw1 GIT_COMMITTER_EMAIL=194433969+AhmedQw1@users.noreply.github.com
git add -A 2>/dev/null; git diff --cached --shortstat; git commit -qm "Monster Suit 0.6.0: clear for new players

Co-Authored-By: Claude Opus 5.6 <noreply@anthropic.com>"; git log --oneline -1; git status --short | head -5
B="C:/Users/build/My project/Builds"; [ -e "$B/Monster Suit 0.6.0" ] && { echo "folder exists"; exit 1; }
powershell -NoProfile -Command "robocopy '$S/game86' '$B/Monster Suit 0.6.0' /E /NFL /NDL /NJH /NJS /NP /XD MonsterSuit_BackUpThisFolder_ButDontShipItWithYourGame MonsterSuit_BurstDebugInformation_DoNotShip | Out-Null; & '$S/proj/Installer/Make installer.bat' -Game '$B/Monster Suit 0.6.0'" | tail -4 | cut -c1-200; ls -la "$B" | cut -c25-120; date +%T
