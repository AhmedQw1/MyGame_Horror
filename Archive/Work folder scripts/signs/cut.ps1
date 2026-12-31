param($page,$list,$to)
Add-Type -AssemblyName System.Drawing; $b=[System.Drawing.Bitmap]::FromFile($page)
foreach($l in Get-Content $list){$q=$l.Split(',');$r=New-Object System.Drawing.Rectangle([int]$q[1]),([int]$q[2]),([int]$q[3]),([int]$q[4]);$c=$b.Clone($r,[System.Drawing.Imaging.PixelFormat]::Format24bppRgb);$c.Save((Join-Path $to ($q[0]+'_color.png')),[System.Drawing.Imaging.ImageFormat]::Png);$c.Dispose()}
$b.Dispose()
