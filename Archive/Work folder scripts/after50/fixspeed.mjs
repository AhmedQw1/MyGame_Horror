import fs from 'fs'; const f='after50/speed84.mjs'; let t=fs.readFileSync(f,'utf8');
t=t.replace(/<li>On High, the level crossing.*?<\/li>/,'<li>A few places got slower, by about 10%: on High the level crossing and the last part of the street, on Medium the scrapyard. Everything else outside is level or faster.</li>');
t=t.replace('They are only for comparing.</p>','They are only for comparing. The drive was measured with the finished game, the 15 places with a build from a few hours before.</p>');
fs.writeFileSync(f,t);
