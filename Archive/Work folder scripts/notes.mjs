import fs from 'fs';const F='C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/proj/CHANGELOG.md';let t=fs.readFileSync(F,'utf8');const nl=t.includes('\r\n')?'\r\n':'\n';
const a='### Small things'+nl;if(t.split(a).length<2)throw 1;
const n=`### Consistency pass on the Costume Works
- Every room, the yard and the drive were checked by a new automatic check. The old map had 193 places to look at: things that floated, cut into each other, hung on the wrong wall, or could be walked through. They are fixed, or listed with the reason why they are right.
- The road no longer ends behind the van. A fallen fir closes it, the van cannot reverse past it, and the ground goes on into hills and rows of far trees.
- The gaps along the industrial street are closed with halls, yard walls, fences and stacked containers.
- Light no longer leaks along the walls, and the bright patches on walls and ceilings are gone.
- Small print on signs and posters is larger and darker.

`;
t=t.replace(a,()=>n.replace(/\n/g,nl)+a);const b='- **Monster Suit > Make a new map...**';if(!t.includes(b))throw 2;
t=t.replace(b,()=>'- **Monster Suit > Check the Costume Works** lists what floats, overlaps, has the wrong size, blocks a way or hides an item. It also runs at the end of every rebuild.'+nl+b);fs.writeFileSync(F,t);
