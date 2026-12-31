// writes speed84.html from the measurements: s83.txt (15 places) and drive84.txt (whole drive)
import fs from 'fs'; const fps=ms=>Math.round(1000/ms), avg=a=>a.reduce((x,y)=>x+y,0)/a.length;
const spots=[[17.89,16.64],[18.60,17.62],[24.82,24.11]].map(([a,b])=>[fps(a),fps(b)]);
const d={}; for(const l of fs.readFileSync('after50/drive84.txt','utf8').split('\n')){ const m=l.match(/^(\d) (\S+) Road took .*?fps (\d+).*?Yard took .*?fps (\d+)/); if(m) (d[m[1]+m[2]]??=[]).push([+m[3],+m[4]]) }
const g=(q,v,i)=>Math.round(avg(d[q+v].map(x=>x[i]))); const L=['Low','Medium','High'], old='game66b', now='game85';
const row=(t,a,b)=>`<tr><td>${t}</td><td>${a}</td><td>${b}</td></tr>`; const rows=[...L.map((n,q)=>row('The drive, '+n,g(q,old,0),g(q,now,0))),...L.map((n,q)=>row('15 places on foot, '+n,...spots[q]))].join('');
console.log(rows.replace(/<\/tr>/g,'\n').replace(/<[^>]+>/g,' '));
fs.writeFileSync('after50/speed84.html',`<p>Measured on your laptop with the charger in, both versions taking turns. The test slows the game down a little, so these numbers are lower than when you play. They are only for comparing. The drive was measured with the finished game, the 15 places with a build from a few hours before.</p>
<table><thead><tr><th>Pictures per second</th><th>0.4.2</th><th>0.5.0</th></tr></thead><tbody>${rows}</tbody></table>
<p>The game folder grew by 81 MB, from 1,173 to 1,253 MB, and the installer by 31 MB, from 542 to 573 MB.</p>
<p>The map check went over 9,321 pieces and found nothing floating, overlapping or in the way. A test player walked to 89,246 places and found no spot to get stuck or to leave the map. Nights with 1, 2 and 4 players and an online night, with the drive and the escape, were all won without errors.</p>
<h2>Still not good</h2><ul><li>A few places got slower, by about 10%: on High the level crossing and the last part of the street, on Medium the scrapyard. Everything else outside is level or faster.</li><li>The moonlit edges of the street look a bit like snow.</li><li>All of this was tested by automatic players. How the drive feels and sounds with friends is for you to judge.</li></ul>`);
