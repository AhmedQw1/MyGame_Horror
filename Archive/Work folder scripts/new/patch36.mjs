import fs from 'fs'; const D='st2/Assets/MonsterSuit/'; const E=(f,...rs)=>{ let t=fs.readFileSync(D+f,'utf8'); for(const [a,b] of rs){ if(t.split(a).length!==2) throw f+' '+t.split(a).length+' '+a.slice(0,90); t=t.replace(a,()=>b); } fs.writeFileSync(D+f,t); };
E('Editor/Art.cs',
 ['{ "black", C("0c0c0d", 0.35f) }, { "paper", C("b8a980", 0.05f) }, { "chrome", C("8a8c8e", 0.6f, 0.8f) }, { "brass", C("8a6428", 0.5f, 0.7f) }','{ "black", T("rusty_painted_metal", 1.1f, "131316", 0.8f) }, { "paper", T("damaged_plaster", 0.7f, "b8a980", 0.3f, 0.25f) }, { "chrome", T("metal_plate", 0.9f, "8a8c8e") }, { "brass", T("rusty_metal_04", 1.1f, "8a6428") }'],
 ['{ "bone", C("b9ab8c", 0.3f) }','{ "bone", T("damaged_plaster", 0.8f, "b9ab8c", 0.8f, 0.4f) }'],
 ['{ "cable", C("101011", 0.3f) }, { "foam", C("a08a52", 0.03f) }, { "whitepaint", C("a8a695", 0.2f) }','{ "cable", T("rubber_tiles", 0.5f, "121213", 0.7f) }, { "foam", T("rough_linen", 0.5f, "a08a52", 0.3f) }, { "whitepaint", T("rusty_painted_metal", 1.3f, "a8a695", 0.7f) }'],
 ['{ "hazard red", C("9a1d12", 0.32f) }','{ "hazard red", T("rusty_painted_metal", 1.3f, "9a1d12", 0.8f) }'],
 ['{ "sign back", C("171513", 0.2f) }','{ "sign back", T("plywood", 1.8f, "1d1916", 0.6f) }'],
 ['{ "rope", C("6f5534", 0.04f) }, { "coal", C("0b0b0c", 0.32f) }','{ "rope", T("hessian_230", 0.2f, "6f5534", 0.3f) }, { "coal", T("rebar_reinforced_concrete", 0.6f, "111113", 1.2f) }']);
