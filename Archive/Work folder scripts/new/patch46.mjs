import fs from 'fs';
const root='C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/st2/Assets/MonsterSuit/';
function sub(file, pairs){ let t=fs.readFileSync(root+file,'utf8'); for(const [a,b] of pairs){ const n=t.split(a).length-1; if(n!==1){ console.log('NOT ONCE ('+n+') in '+file+': '+a.slice(0,90)); process.exitCode=1; continue; } t=t.replace(a,()=>b); } fs.writeFileSync(root+file,t); console.log('ok '+file); }
sub('Editor/Check.cs',[
 ['Scripts_(scene); Reach(); Ways(); Collect(roots); Solids();','Scripts_(scene); Reach(); Ways(); Floors.Run(roots, Head, Found); Collect(roots); Solids();'],
]);
sub('Editor/Grounds.cs',[
 ['        // ---------- the back of the factory ----------','        /// <summary>What the ground behind the factory is made of, the way its surface paints it: the old lane, gravel where trucks drove, the forest.</summary>\n        internal static Floor.Kind Soil(float x, float z) => Mathf.Abs(z - Lane) < 3.2f && x > -49 && x < 56 ? Floor.Kind.Stone : Wild(x, z, z < Bank) > 0.5f ? Floor.Kind.Dirt : Floor.Kind.Gravel;\n\n        // ---------- the back of the factory ----------'],
]);
sub('Scripts/PlayerAvatar.cs',[
 ['Sfx.At(Suit.Value ? "step_suit" : drop > 2f ? "step_metal" : "step", transform.position','Sfx.At(Suit.Value ? "step_suit" : Floor.Sound(Floor.At(transform.position)), transform.position'],
 ['var p = transform.position; float drop = p.y; p.y = 0; var from','var p = transform.position; p.y = 0; var from'],
]);
sub('Editor/Sounds.cs',[
 ['step_metal|E|.5|18|\n','step_metal|E|.5|18|\nstep_wood|E|.42|14|\nstep_tile|E|.42|14|\nstep_soft|E|.34|9|\nstep_gravel|E|.42|15|\nstep_grass|E|.34|10|\nstep_dirt|E|.36|10|\n'],
]);
