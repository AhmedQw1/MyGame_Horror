import fs from 'fs';const P='C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/proj/Assets/MonsterSuit/Art/Props/';
for(const n of['Fir_color.png.meta','FirFar_color.png.meta']){let t=fs.readFileSync(P+n,'utf8');const u=t.replace('  streamingMipmaps: 1','  streamingMipmaps: 0').replace(/(\n    aniso: )4/,'$116');if(u===t)throw n;fs.writeFileSync(P+n,u);console.log(n,'ok')}
