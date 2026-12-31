import fs from 'fs';
const rep=(f,pairs)=>{let s=fs.readFileSync(f,'utf8');for(const[a,b]of pairs){if(!s.includes(a))throw new Error(f+': '+a.slice(0,70));s=s.split(a).join(b);}fs.writeFileSync(f,s);};
const M='proj/Assets/MonsterSuit/Editor/';
rep(M+'Art.cs',[["looks.TryGetValue(key, out var look);","bool thin = key.EndsWith(\" thin\"); looks.TryGetValue(thin ? key.Substring(0, key.Length - 5) : key, out var look);"],["m.SetFloat(\"_Cull\", cut ||","m.SetFloat(\"_Cull\", thin || cut ||"]]);
rep(M+'Furnish.cs',[["k == 1 ? \"cloth gray\" : \"cloth white\"","k == 1 ? \"cloth gray thin\" : \"cloth white thin\""]]);
