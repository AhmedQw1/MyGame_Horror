import fs from 'fs';import path from 'path';
const root=process.argv[2]+'/Assets/MonsterSuit/Art';const out={};let n=0;
const walk=d=>{for(const f of fs.readdirSync(d,{withFileTypes:true})){const p=path.join(d,f.name).replace(/\\/g,'/');if(f.isDirectory())walk(p);else if(/\.(png|jpg|jpeg|tga|exr|hdr)\.meta$/i.test(p))test(p)}};
function test(p){const a=p.slice(p.indexOf('Assets/'),-5),N=path.basename(a).replace(/\.[^.]+$/,''),t=fs.readFileSync(p,'utf8');n++;
 const g=k=>{const m=t.match(new RegExp('\\n\\s+'+k+': (-?\\d+)'));return m?+m[1]:null};
 const data=/_(mask|detail|arm|height|fur)$/.test(N),big=/\/(Surfaces|Characters|Signs)\//.test(a),sheet=N.startsWith('Mascots_'),half=/^(Merry|Containers)_/.test(N);
 let max=sheet?data?2048:4096:data?1024:big||half?2048:1024;if(N.endsWith('_height'))max=512;
 const tree=/^(Fir_|FirFar_|Bush_)/.test(N),an=tree?16:a.includes('/Surfaces/')?8:4,st=tree?0:1;
 const bad=[];if(g('maxTextureSize')!==max)bad.push('size '+g('maxTextureSize')+'>'+max);if(g('aniso')!==an)bad.push('aniso '+g('aniso')+'>'+an);if(g('streamingMipmaps')!==st)bad.push('stream '+g('streamingMipmaps')+'>'+st);
 if(bad.length)(out[bad.join(', ')]??=[]).push(a.replace('Assets/MonsterSuit/Art/',''))}
walk(root);console.log(n,'pictures');for(const k in out)console.log(k,out[k].length,out[k].slice(0,8).join(' '));
