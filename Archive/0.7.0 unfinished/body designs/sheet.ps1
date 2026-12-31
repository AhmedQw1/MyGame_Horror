param($out,[int]$h,[string[]]$f)
Add-Type -AssemblyName System.Drawing
$f=$f -split ','; $im=$f|%{[Drawing.Image]::FromFile((Resolve-Path $_))}; $w=($im|%{[int]($_.Width*$h/$_.Height)}|measure -sum).Sum
$b=New-Object Drawing.Bitmap ([int]$w),$h; $g=[Drawing.Graphics]::FromImage($b); $g.InterpolationMode='HighQualityBicubic'; $x=0
foreach($i in $im){$ww=[int]($i.Width*$h/$i.Height);$g.DrawImage($i,$x,0,$ww,$h);$x+=$ww;$i.Dispose()}
$b.Save((Join-Path (pwd) $out),[Drawing.Imaging.ImageFormat]::Png)
