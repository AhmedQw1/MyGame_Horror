# Turns a finished game folder into one file: Builds\MonsterSuitSetup-<version>.exe
#   Make installer.bat                                  the newest "Monster Suit <version>" folder in Builds
#   Make installer.bat -Game "D:\Some\Monster Suit 0.5.0"   this one
#   Make installer.bat -Again                           replaces an installer of the same version
param([string]$Game, [string]$Out, [switch]$Again)
$ErrorActionPreference = 'Stop'
$builds = Join-Path (Split-Path $PSScriptRoot) 'Builds'
function Stop-Here($why) { Write-Host "No installer: $why" -ForegroundColor Red; exit 1 }

if (-not $Game) {
    if (-not (Test-Path $builds)) { Stop-Here "there is no Builds folder at $builds" }
    $newest = Get-ChildItem $builds -Directory | Where-Object { $_.Name -match '^Monster Suit \d+\.\d+\.\d+$' -and (Test-Path (Join-Path $_.FullName 'MonsterSuit.exe')) } | Sort-Object { [version]($_.Name -replace '^Monster Suit ', '') } | Select-Object -Last 1
    if (-not $newest) { Stop-Here 'Builds has no folder that is called "Monster Suit" and a version, such as "Monster Suit 0.4.1"' }
    $Game = $newest.FullName
}
$Game = (Resolve-Path $Game).Path.TrimEnd('\')
if (-not (Test-Path (Join-Path $Game 'MonsterSuit.exe'))) { Stop-Here "MonsterSuit.exe is not in $Game" }
if ((Split-Path $Game -Leaf) -notmatch '(\d+\.\d+\.\d+)$') { Stop-Here 'the name of the game folder has to end with the version, such as "Monster Suit 0.4.1"' }
$version = $Matches[1]
# The game knows its own version. If the folder says something else, one of the two is wrong.
$inside = [Text.Encoding]::ASCII.GetString([IO.File]::ReadAllBytes((Join-Path $Game 'MonsterSuit_Data\globalgamemanagers')))
if (-not $inside.Contains($version)) { Stop-Here "the folder says $version, but the game in it is another version" }

if (-not $Out) { $Out = Split-Path $Game }
$file = Join-Path $Out "MonsterSuitSetup-$version.exe"
if ((Test-Path $file) -and -not $Again) { Stop-Here "$file is already there. Raise the version, or add -Again to replace it" }

$iscc = foreach ($p in "$env:LOCALAPPDATA\Programs", $env:ProgramFiles, ${env:ProgramFiles(x86)}) { foreach ($n in 7, 6) { Join-Path $p "Inno Setup $n\ISCC.exe" } }
$iscc = $iscc | Where-Object { Test-Path $_ } | Select-Object -First 1
if (-not $iscc) { Stop-Here 'Inno Setup is not installed. It is free: https://jrsoftware.org/inno-setup/downloads' }

Write-Host "Packing Monster Suit $version. This takes a few minutes."
& $iscc /Qp "/DVersion=$version" "/DGame=$Game" "/DOut=$Out" (Join-Path $PSScriptRoot 'MonsterSuit.iss')
if ($LASTEXITCODE -ne 0) { Stop-Here "Inno Setup stopped with number $LASTEXITCODE" }
Write-Host ("Done: {0} ({1:N0} MB)" -f $file, ((Get-Item $file).Length / 1MB)) -ForegroundColor Green
