// how.mjs: four pictures for the help page, cut out of pictures of the running game. node how.mjs name=file:x:y:w:bright ...
import fs from 'fs'; import { execFileSync } from 'child_process'; import path from 'path';
const D = path.dirname(process.argv[1]).replace(/\\/g, '/'), O = D + '/out', EDGE = 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe';
for (const a of process.argv.slice(2)) {
  const [name, rest] = a.split('='); const m = rest.match(/^(.*\.(?:png|jpg)):(\d+):(\d+):(\d+):([\d.]+)$/); const [, file, x, y, w, b] = m; const W = 800, H = 660, k = W / w;
  const html = `<body style="margin:0;width:${W}px;height:${H}px;overflow:hidden;background:#0c0a08"><img src="file:///${file}" style="position:absolute;left:${-x * k}px;top:${-y * k}px;width:${1920 * k}px;filter:brightness(${b}) contrast(1.05)"><div style="position:absolute;inset:0;background:linear-gradient(transparent 55%, #0c0a08d0)"></div></body>`;
  fs.writeFileSync(`${D}/${name}.html`, html); execFileSync(EDGE, ['--headless=new', '--disable-gpu', '--hide-scrollbars', '--no-first-run', '--allow-file-access-from-files', '--virtual-time-budget=2500', `--user-data-dir=${D}/profile`, `--window-size=${W},${H}`, `--screenshot=${O}/${name}.png`, `file:///${D}/${name}.html`], { stdio: 'ignore' }); console.log(name, fs.statSync(`${O}/${name}.png`).size);
}
