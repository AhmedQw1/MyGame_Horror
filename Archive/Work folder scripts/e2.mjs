import fs from 'fs';
const p=process.argv[2]+'/Editor/GrayTestBuilder.cs';let s=fs.readFileSync(p,'utf8');
s=s.replace("        [MenuItem(\"Monster Suit/Build test game for Windows\")]","        /// <summary>Rebuilds the scene and the test game in one go, for a build without the editor window.</summary>\n        public static void BuildAll() { Build(); BuildGame(); }\n\n        [MenuItem(\"Monster Suit/Build test game for Windows\")]");
fs.writeFileSync(p,s);
