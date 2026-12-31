s(){ powershell -NoProfile -File sheet.ps1 $1 $2 $3 2>&1 | head -5; }
s s1.png 900 A_front.png,A_side.png,B_front.png,C_front.png & s s2.png 600 A_face.png,B_face.png,C_face.png & s s3.png 600 A_open.png,B_open.png,C_open.png & s s4.png 700 A_outline.png,B_outline.png,C_outline.png,A_door.png,B_door.png,C_door.png & wait
