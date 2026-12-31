import fs from 'fs'; import {ed} from './ed.mjs'
let f='st2/Assets/MonsterSuit/Editor/Grounds.cs',t=fs.readFileSync(f,'utf8'); t=t.replace('"MascotsOld far" : "Mascots far"); pieces = told;','"MascotsOld far" : "Mascots far"); pieces = told; put.RemoveAt(put.Count - 1);')
const a=t.indexOf('foreach (float turn in new[] { 45f, -45f }) for (int i = -1'), b=t.indexOf('\n',a); if(a<0) throw 1; t=t.slice(0,b).replace(/\r$/,'')+' twice = false;\n'+t.slice(b+1); fs.writeFileSync(f,t)
ed('Editor/Art.cs',[['(light && solid && bounces ? StaticEditorFlags.ContributeGI','(light && solid && bounces && !b.mat.name.EndsWith(" far") ? StaticEditorFlags.ContributeGI']])
