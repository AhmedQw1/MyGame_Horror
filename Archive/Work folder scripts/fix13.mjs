import fs from 'fs';
const rep=(f,pairs)=>{let s=fs.readFileSync(f,'utf8');for(const[a,b]of pairs){if(!s.includes(a))throw new Error(f+': '+a.slice(0,70));s=s.split(a).join(b);}fs.writeFileSync(f,s);};
rep('draft/SettingsView.cs',[
['"Film grain", ""','"Film grain", "A little noise over the picture, like old film."'],
['"Music", ""','"Music", "The menu, and the low tone when something is near."'],
['"Mouse speed", ""','"Mouse speed", "How far you turn when you move the mouse."'],
['"Turn up and down around", "Push forward to look down."','"Invert up and down", "Push the mouse or stick forward to look down."'],
['"Run", ""','"Run", "Hold the key while you run, or press it once to keep running."'],
['"Crouch", ""','"Crouch", "Hold the key while you crouch, or press it once to stay down."'],
['"First lesson", "Shows','"First lesson", "Shows'],
]);
rep('draft/Screens.cs',[['"side"); Ui.Text(b, "Join a night", "h2")','"side"); b.style.paddingTop = 0; Ui.Text(b, "Join a night", "h2")']]);
