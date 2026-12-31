const body=`Mr. Hush and his apron.

- His legs no longer go through the apron, in the main menu and when he walks, chases, kneels or grabs somebody.
- Closing the last page of a menu with Esc works cleanly.
- Installing a newer version shows its icon at once.

**To play:** download MonsterSuitSetup-0.4.2.exe below and double-click it. If Windows shows a blue warning, click "More info", then "Run anyway". An older version is replaced, and your settings stay.
`;
const u='https://github.com/AhmedQw1/MyGame_Horror/releases/new?tag=v0.4.2&title='+encodeURIComponent("Monster Suit 0.4.2: Mr. Hush's apron").replace(/'/g,'%27')+'&body='+encodeURIComponent(body).replace(/'/g,'%27').replace(/\(/g,'%28').replace(/\)/g,'%29').replace(/\*/g,'%2A');
console.log(u.length+'\n'+u);
