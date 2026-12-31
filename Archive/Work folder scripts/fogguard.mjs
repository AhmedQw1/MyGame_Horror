import fs from 'fs';
const M='proj/Assets/MonsterSuit/Editor/';
const edit=(f,fn)=>{let s=fs.readFileSync(M+f,'utf8');const crlf=s.includes('\r\n');s=s.replace(/\r\n/g,'\n');const n=fn(s);if(n===s)throw new Error('no change '+f);fs.writeFileSync(M+f,crlf?n.replace(/\n/g,'\r\n'):n);};
edit('Setup.cs',s=>{
  s=s.replace('Add<VolumetricFogRendererFeature>(r); ','\n#if VOLUMETRIC_FOG\n            Add<VolumetricFogRendererFeature>(r);\n#endif\n            ');
  const a=s.indexOf('            var fog = Add<FogVolumeComponent>();'), b=s.indexOf('            var ssr = Add<');
  if(a<0||b<0)throw new Error('fog block');
  return s.slice(0,a)+'#if VOLUMETRIC_FOG\n'+s.slice(a,b)+'#endif\n'+s.slice(b);
});
edit('Factory.cs',s=>s.replace(' d.affectsVolumetricFog = true;','\n#if VOLUMETRIC_FOG\n            d.affectsVolumetricFog = true;\n#endif\n           '));
const sh=fs.readFileSync(M+'Shell.cs','utf8').split('\n')[201];console.log(sh.slice(150,420));
const p='proj/ProjectSettings/ProjectSettings.asset';let t=fs.readFileSync(p,'utf8');t=t.replace('scriptingDefineSymbols: {}','scriptingDefineSymbols:\n    Standalone: VOLUMETRIC_FOG');fs.writeFileSync(p,t);
