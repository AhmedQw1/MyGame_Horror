Stop-Process -Id 14800 -Confirm:$false -ErrorAction SilentlyContinue
$o = 'C:\Users\build\My project\Library\PackageCache'; $n = 'C:\Users\build\AppData\Local\Temp\claude\s\373043961764\scratchpad\proj\Library\PackageCache'
foreach ($d in Get-ChildItem $n -Directory) { $from = Join-Path $o $d.Name; if (Test-Path $from) { robocopy $from $d.FullName /E /XC /XN /XO /NFL /NDL /NJH /NJS /NP /MT:16 | Out-Null } else { "not in the other project: " + $d.Name } }
