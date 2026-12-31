import fs from 'fs'; let F='proj/Assets/MonsterSuit/Editor/Art.cs',s=fs.readFileSync(F,'utf8');
const a='            { "PersonTag", '; if(s.split(a).length!==2) console.log('!!');
const g=n=>`{ "${n}", new Look { tint = Hex("c4d0d0"), smooth = 0.8f, alpha = 0.07f } }, `;
s=s.replace(a,'            // These came without a picture of their own, because they are glass.\n            '+g('wall_clock_1')+g('hanging_picture_frame_03_2')+g('hanging_industrial_lamp_1').replace('0.07f','0.22f')+'\n'+a); fs.writeFileSync(F,s);
