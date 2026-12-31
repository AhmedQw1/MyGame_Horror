import fs from 'fs';
const rep=(f,pairs)=>{let s=fs.readFileSync(f,'utf8');for(const[a,b]of pairs){if(!s.includes(a))throw new Error(f+': '+a.slice(0,70));s=s.split(a).join(b);}fs.writeFileSync(f,s);};
rep('draft_ui/Style.uss',[
['margin-left: -10px; -unity-background-scale-mode: scale-to-fit; background-image: resource("Pictures/Logo"); margin-bottom: 34px; }','margin-left: -14px; flex-shrink: 0; background-size: contain; background-repeat: no-repeat; background-position-x: left; background-image: resource("Pictures/Logo"); margin-bottom: 34px; }'],
['.pagehead { flex-direction: row;','.pagehead { flex-shrink: 0; flex-direction: row;'],
['.tabs { flex-direction: row;','.tabs { flex-shrink: 0; flex-direction: row;'],
['.tab { height: 56px;','.tab { -unity-text-align: middle-left; height: 56px;'],
['.split { flex-direction: row; flex-grow: 1; }','.split { flex-direction: row; flex-grow: 1; flex-shrink: 1; min-height: 0; }'],
['.keybtn { width: 210px;','.keybtn { -unity-text-align: middle-left; width: 210px;'],
['.foot { flex-direction: row;','.foot { flex-shrink: 0; flex-direction: row;'],
['.small { height: 52px;','.small { -unity-text-align: middle-center; height: 52px;'],
['.unity-scroller--vertical { width: 8px; }','.unity-scroller--vertical { width: 8px; background-color: rgba(0, 0, 0, 0); border-width: 0; }'],
['.setrow { flex-direction: row;','.setrow { flex-shrink: 0; flex-direction: row;'],
]);
rep('draft/SettingsView.cs',[['" frames per second   " + SystemInfo.graphicsDeviceName','" frames per second on " + SystemInfo.graphicsDeviceName.Replace(" with Max-Q Design", "")']]);
