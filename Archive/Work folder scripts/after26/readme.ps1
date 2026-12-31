Add-Type -AssemblyName System.Drawing
$s='C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/'; $o=$s+'proj/Docs/Pictures/'
$enc=[System.Drawing.Imaging.ImageCodecInfo]::GetImageEncoders()|?{$_.MimeType -eq 'image/jpeg'}; $par=New-Object System.Drawing.Imaging.EncoderParameters 1; $par.Param[0]=New-Object System.Drawing.Imaging.EncoderParameter ([System.Drawing.Imaging.Encoder]::Quality),([long]86)
foreach($l in @('try/fin1/e9_off.jpg,factory,1','after26/speed/drive2/trip_1_03_p0.png,car,1','after26/speed/drive2/trip_2_11_p0.png,drive,1','trace/fun2/wear2.png,merry,0.94','trace/fun2/show1_1.png,show,0.94','trace/fun2/event4_1.png,parade,0.94','trace/fun2/lost.png,theater,0.94')){
 $f,$n,$k=$l.Split(','); $k=[double]$k; $i=[System.Drawing.Image]::FromFile($s+$f); $b=New-Object System.Drawing.Bitmap 1280,720; $g=[System.Drawing.Graphics]::FromImage($b); $g.InterpolationMode='HighQualityBicubic'
 $src=New-Object System.Drawing.RectangleF 0,0,($i.Width*$k),($i.Height*$k); $g.DrawImage($i,(New-Object System.Drawing.RectangleF 0,0,1280,720),$src,'Pixel'); $b.Save($o+$n+'.jpg',$enc,$par); $g.Dispose();$b.Dispose();$i.Dispose() }
