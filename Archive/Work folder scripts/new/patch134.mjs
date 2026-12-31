// even a list that nobody will ever write fits: when nothing else helps, only the first jobs are shown; the car's nose stays out of the hill too
import fs from 'fs';
const S='C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/',C=S+'st2/Assets/MonsterSuit/Scripts/';
const ed=(p,l)=>{let t=fs.readFileSync(p,'utf8');for(const[a,b,n]of l){if(t.split(a).length!==(n||1)+1)throw p+' '+t.split(a).length+' '+a.slice(0,140);t=t.split(a).join(b)}fs.writeFileSync(p,t)};
ed(C+'BoardView.cs',[
 ['Folded(s.lines, 99)','Folded(s.lines, Most)',2],
 ['        public void Fill(Sheet s)\n','        /// <summary>How many open jobs may stand on the sheet. Only a list far longer than any in the game ever needs this.</summary>\n        int Most => fold < 4 ? 99 : Mathf.Max(2, 13 - 2 * (fold - 3)); const int Last = 8;\n        public void Fill(Sheet s)\n'],
 ['while (size > Smallest && Guess(s, size) * size > room) size -= 0.02f; Draw();','while (size > Smallest && Guess(s, size) * size > room) size = Mathf.Max(Smallest, size - 0.02f); while (fold < Last && fold > 2 && Guess(s, size) * size > room) fold++; Draw();'],
 ['Draw(); wait = Time.frameCount; } else settled = true;','Draw(); wait = Time.frameCount; } else if (Used > 1f && fold < Last) { fold++; Draw(); wait = Time.frameCount; } else settled = true;'],
]);
ed(C+'Van.cs',[['across = Mathf.Abs(side) - (Road.TunnelWall - 0.6f)','across = Mathf.Abs(side) - (Road.TunnelWall - 1.1f)']]);
