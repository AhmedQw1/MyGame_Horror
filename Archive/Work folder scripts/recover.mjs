// recover.mjs <text to look for> <target folder>: takes my last command that contains the text and writes its "cat > X <<'E'" files.
import fs from 'fs'; import path from 'path';
const [, , needle, out] = process.argv; const log = 'C:/Users/build/.claude/projects/C--Windows-System32/4623d77b-0b24-4f88-ae1d-dec13fc4b8b0.jsonl';
let found = null;
for (const line of fs.readFileSync(log, 'utf8').split('\n')) {
  if (!line.includes(needle)) continue; let o; try { o = JSON.parse(line); } catch { continue; }
  for (const c of o?.message?.content ?? []) if (c.type === 'tool_use' && typeof c.input?.command === 'string' && c.input.command.includes(needle) && c.input.command.length > (found?.length ?? 0)) found = c.input.command;
}
if (!found) throw new Error('not found');
const re = /(?:^|; )cat > (\S+) <<'E'\n([\s\S]*?)\nE$/gm; let m, n = 0;
while ((m = re.exec(found))) { fs.writeFileSync(path.join(out, m[1]), m[2] + '\n'); console.log(m[1], m[2].split('\n').length); n++; }
console.log(n, 'files');
