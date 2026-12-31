Add-Type -AssemblyName System.Drawing
$s='C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/'
$enc=[System.Drawing.Imaging.ImageCodecInfo]::GetImageEncoders()|?{$_.MimeType -eq 'image/jpeg'}; $par=New-Object System.Drawing.Imaging.EncoderParameters 1; $par.Param[0]=New-Object System.Drawing.Imaging.EncoderParameter ([System.Drawing.Imaging.Encoder]::Quality),([long]86)
$i=[System.Drawing.Image]::FromFile($s+'trace/fun2/event4_1.png'); $k=$i.Width/1280.0; $b=New-Object System.Drawing.Bitmap 1280,720; $g=[System.Drawing.Graphics]::FromImage($b); $g.InterpolationMode='HighQualityBicubic'
$src=New-Object System.Drawing.RectangleF (330*$k),(125*$k),(910*$k),(512*$k); $g.DrawImage($i,(New-Object System.Drawing.RectangleF 0,0,1280,720),$src,'Pixel'); $b.Save($s+'proj/Docs/Pictures/parade.jpg',$enc,$par); $g.Dispose();$b.Dispose();$i.Dispose()
