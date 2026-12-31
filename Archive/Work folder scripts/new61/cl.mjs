import fs from 'fs';const p='CHANGELOG.md';let s=fs.readFileSync(p,'utf8');const crlf=s.includes('\r\n');s=s.replace(/\r\n/g,'\n');if(s.includes('## 0.6.1'))throw 'there';
const t=`## 0.6.1 - 2026-12-31

Repairs. No new places, jobs or monsters.

### Repaired
- If everybody else is out or safe and the last friend loses the connection, the night waits up to 75 seconds for them. Six o'clock still ends it.
- You can no longer skip the car by walking out of the gate. On foot counts once the car has left.
- Whoever the car leaves behind now reads "Run out of the gate", with the mark at the gate.
- If the only driver drops out, the car does not drive off empty. It is parked again, and somebody else can take the wheel.
- One player clocking in no longer ends the first lesson for everybody for good. The clock says who is still learning, and a second hold starts anyway.
- The bow at the end of the show works in the suit, and your friends see it.
- Somebody who stands in the staff door no longer stops the night from starting. After a while they are moved in.
- If Mr. Hush hunts somebody during the show, it says that he stopped it. It comes once more that night.

### Less help against Mr. Hush
- "He checks you", "He is after you" and the other lines about him come only the first two times on Normal and Hard. Easy keeps them.
- The three ways to escape him are explained after his first visit, not when he arrives.
- Captions are two switches now, under Settings, Sound. Speech is on. Sounds are off, and were switched off once for everybody. Switch them on if you cannot hear well.

### He hears you
- Mr. Hush and the empty suits hear your steps. Running carries far, walking a little, and crouching almost not at all.

`;s=s.replace('## 0.6.0 -',()=>t+'## 0.6.0 -');fs.writeFileSync(p,crlf?s.replace(/\n/g,'\r\n'):s);
