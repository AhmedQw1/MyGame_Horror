import fs from 'fs';const rep=(f,a,b)=>{let s=fs.readFileSync(f,'utf8');if(!s.includes(a))throw new Error(f+' '+a);fs.writeFileSync(f,s.replace(a,b))};const E='proj/Assets/MonsterSuit/Editor/';
rep(E+'Furnish.cs','Hang(5f, 16f, 4.6f, 1.6f, 14, true);','Hang(5f, 16f, 4.6f, 1.6f, 14, true); Hang(3.25f, 11.6f, 4.6f, 2.3f, 6, false);');
rep(E+'Works.cs','new Vector3(0.24f, 0.8f, -0.12f), Yaw(200)','new Vector3(0.12f, 0.8f, -0.1f), Yaw(185)');
