Add-Type -AssemblyName System.Drawing
$c=[Drawing.Imaging.ImageCodecInfo]::GetImageEncoders()|?{$_.MimeType -eq 'image/jpeg'}; $p=New-Object Drawing.Imaging.EncoderParameters 1; $p.Param[0]=New-Object Drawing.Imaging.EncoderParameter([Drawing.Imaging.Encoder]::Quality,[long]86)
foreach($n in 'A','B','C'){foreach($k in 'front','side','face','open','outline','door'){$i=[Drawing.Image]::FromFile("$pwd\${n}_$k.png");$i.Save("$pwd\page\${n}_$k.jpg",$c,$p);$i.Dispose()}}
$i=[Drawing.Image]::FromFile("$pwd\now_front.png");$i.Save("$pwd\page\now.jpg",$c,$p)
