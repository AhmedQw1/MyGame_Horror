# Installs, starts, replaces and removes the game the way a friend would. Writes test.txt beside itself.
param([string]$Old, [string]$New, [string]$Game, [string]$Version)
$here = $PSScriptRoot; $log = "$here\test.txt"; Set-Content $log "start $(Get-Date -Format HH:mm:ss)"
$app = "$env:LOCALAPPDATA\Programs\Monster Suit"; $save = "$env:USERPROFILE\AppData\LocalLow\AhmedQw1\Monster Suit"
$desk = Join-Path ([Environment]::GetFolderPath('Desktop')) 'Monster Suit.lnk'; $menu = Join-Path ([Environment]::GetFolderPath('Programs')) 'Monster Suit.lnk'
function Say($t) { Write-Host $t; Add-Content $log $t }
function Must($what, $good) { if ($good) { Say "good   $what" } else { Say "WRONG  $what"; $script:wrong++ } }
$wrong = 0
function Entry { Get-ChildItem 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Uninstall' | Get-ItemProperty | Where-Object { $_.DisplayName -like 'Monster Suit*' } }
function Setup($file, $n) { $t = Get-Date; $p = Start-Process $file -ArgumentList '/VERYSILENT', '/SUPPRESSMSGBOXES', '/NORESTART', "/LOG=`"$here\setup$n.log`"" -PassThru -Wait; Say ("       setup $n ended with $($p.ExitCode) after " + [int]((Get-Date) - $t).TotalSeconds + ' s'); Must "setup $n without an error" ($p.ExitCode -eq 0) }
function Start-FromLink($link, $n) {
    Invoke-Item $link; $p = $null; for ($i = 0; $i -lt 40 -and -not $p; $i++) { Start-Sleep 1; $p = Get-Process MonsterSuit -ErrorAction SilentlyContinue | Where-Object { $_.Path -eq "$app\MonsterSuit.exe" } }
    Must "$n starts the installed game" ($null -ne $p); if (-not $p) { return }
    Start-Sleep 25; $p.Refresh(); Must "$n it runs and answers, window '$($p.MainWindowTitle)'" ($p.Responding -and $p.MainWindowHandle -ne 0); $p.CloseMainWindow() | Out-Null; if (-not $p.WaitForExit(20000)) { Say '       it did not close by itself, stopped'; Stop-Process -Id $p.Id -Confirm:$false; Start-Sleep 2 } else { Say '       closed by itself' }
}
$other = @(Get-Process MonsterSuit -ErrorAction SilentlyContinue | ForEach-Object { $_.Id }); if (Get-Process MonsterSuit -ErrorAction SilentlyContinue | Where-Object { $_.Path -like "$app\*" }) { Say 'STOP: the game is running'; exit 1 }
if ((Test-Path $app) -or (Test-Path $desk) -or (Test-Path $menu) -or (Entry)) { Say 'STOP: something is installed already'; exit 1 }
Say "       saved settings before: $(Test-Path $save)"

Setup $Old 1; $e = @(Entry); Must 'one entry, the older version' ($e.Count -eq 1 -and $e[0].DisplayVersion -ne $Version); Set-Content "$app\MonsterSuit_Data\left over from an old version.txt" 'x'

Setup $New 2; $e = @(Entry); Must "replaced: one entry, version $Version" ($e.Count -eq 1 -and $e[0].DisplayVersion -eq $Version); Say "       '$($e[0].DisplayName)' by '$($e[0].Publisher)', icon $($e[0].DisplayIcon), $([int]($e[0].EstimatedSize/1024)) MB"
Must 'old files are gone' (-not (Test-Path "$app\MonsterSuit_Data\left over from an old version.txt"))
$want = Get-ChildItem $Game -Recurse -File | ForEach-Object { $_.FullName.Substring($Game.Length) } | Where-Object { $_ -notmatch 'DoNotShip|DontShip|BackUpThisFolder' } | Sort-Object
$have = Get-ChildItem $app -Recurse -File | ForEach-Object { $_.FullName.Substring($app.Length) } | Where-Object { $_ -notmatch '^\\unins' } | Sort-Object
$diff = Compare-Object $want $have; Must "all $($want.Count) files and nothing else" (-not $diff); $bad = 0; foreach ($f in $want) { if ((Get-FileHash "$Game$f" -Algorithm MD5).Hash -ne (Get-FileHash "$app$f" -Algorithm MD5).Hash) { $bad++ } }; Must 'every file is the same as in the game folder' ($bad -eq 0)
$sh = New-Object -ComObject WScript.Shell; foreach ($l in $desk, $menu) { Must "shortcut $l" ((Test-Path $l) -and $sh.CreateShortcut($l).TargetPath -eq "$app\MonsterSuit.exe") }

Start-FromLink $desk 'desktop shortcut:'
Must 'settings are saved' (Test-Path "$save\settings.json"); $mark = Get-FileHash "$save\settings.json"
$was = "$env:USERPROFILE\AppData\LocalLow\DefaultCompany\My project\settings.json"; if (Test-Path $was) { $a = Get-Content $was -Raw | ConvertFrom-Json; $b = Get-Content "$save\settings.json" -Raw | ConvertFrom-Json; Must 'the settings and buttons from 0.4.0 were taken over' ($a.buttons -eq $b.buttons -and $a.name -eq $b.name -and $a.master -eq $b.master -and $a.preset -eq $b.preset) }

Setup $New 3; $e = @(Entry); Must 'installed over the top: still one entry' ($e.Count -eq 1); Must 'settings are untouched' ((Get-FileHash "$save\settings.json").Hash -eq $mark.Hash)
Start-FromLink $menu 'start menu shortcut:'; $mark = Get-FileHash "$save\settings.json"

$p = Start-Process "$app\unins000.exe" -ArgumentList '/VERYSILENT', '/SUPPRESSMSGBOXES', '/NORESTART' -PassThru -Wait; for ($i = 0; $i -lt 30 -and (Test-Path $app); $i++) { Start-Sleep 1 }
Must 'uninstalled: the folder is gone' (-not (Test-Path $app)); Must 'both shortcuts are gone' (-not (Test-Path $desk) -and -not (Test-Path $menu)); Must 'the entry in Windows is gone' (@(Entry).Count -eq 0)
Must 'the saved settings are still there' ((Test-Path "$save\settings.json") -and (Get-FileHash "$save\settings.json").Hash -eq $mark.Hash)
Say '       what is left:'; Get-ChildItem $save -Recurse -File | ForEach-Object { Say "         $($_.FullName.Substring($save.Length + 1)) $($_.Length)" }
Say "       in the registry: AhmedQw1 $(Test-Path 'HKCU:\Software\AhmedQw1\Monster Suit'), invitation link $(Test-Path 'HKCU:\Software\Classes\monstersuit')"
Must "the other running copy was left alone" (@(Get-Process MonsterSuit -ErrorAction SilentlyContinue | Where-Object { $other -contains $_.Id }).Count -eq $other.Count)
Say "DONE, $wrong wrong, $(Get-Date -Format HH:mm:ss)"
