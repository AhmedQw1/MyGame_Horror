import fs from 'fs'; const P='C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/proj/'; const ed=(f,l)=>{let s=fs.readFileSync(P+f,'utf8');const crlf=s.includes('\r\n');s=s.replace(/\r\n/g,'\n');for(const [a,b] of l){if(s.split(a).length!==2)throw f+': '+a.slice(0,50);s=s.replace(a,()=>b)}fs.writeFileSync(P+f,crlf?s.replace(/\n/g,'\r\n'):s);console.log(f,l.length)};
ed('README.md',[
[`| Pause | Esc | Start |`,`| Talk (hold) | V | Left shoulder |\n| Pause | Esc | Start |`],
[`One player hosts, the others join with the host's IP address (port 7777, UDP). This works on the same home network, or through an app such as Radmin VPN or Hamachi. Joining over the internet with a code is planned.`,
`1. One player picks **Play with friends** and opens a room. Private rooms can only be found with their code, public rooms are also shown in a list.
2. Send the six-letter code or the copied invitation to your friends. They type or paste it and press **Join**.
3. Everybody picks a name and a colour and presses **Ready**. The host chooses the map, how hard the night is, and how many players fit in.

Nobody has to open a port or install a VPN. The game uses a relay of Unity, so players never see each other's address. Without internet the room opens in your home network instead.

- **Somebody drops out:** the game brings them back by itself. Their place, their stitches and their suit are kept.
- **Somebody comes late:** they can join a running night, unless the host switched that off.
- **The host leaves:** the night ends for everybody, with a page that shows how far you got. The night lives on the host's computer.
- **Voice:** hold V. Friends hear you if they are close, and so does Mr. Hush. You can change it to always on, or off.
- **Trouble with someone:** mute or block them in the list of players. The host can remove them.

Everybody needs the same version of the game. If it differs, the game says so before you get in.`],
[`Good files to start with:`,`**Your own map:** use **Monster Suit > Make a new map...** and read [Docs/NEW-MAP.md](Docs/NEW-MAP.md). A new map or quest works online by itself.\n\nGood files to start with:`],
[`and \`Arrival.cs\` with \`Van.cs\` is the drive.`,`\`Arrival.cs\` with \`Van.cs\` is the drive, and the folder \`Online\` holds the room, the connection, the voice and the rules for each crew size.`],
[`- Joining over the internet with a code
- Voice chat
- More maps`,`- More maps`],
]);
ed('CHANGELOG.md',[[`# Changes
`,`# Changes

## 0.2.0 - not released yet

**Playing together over the internet.**

### Rooms
- Open a room and send its six-letter code. No open ports and no VPN app needed.
- Private rooms, and public rooms in a list. The host chooses 1 to 4 places, the map and how hard the night is.
- Names, colours, ready button, and the connection of every player.
- The host can remove players. Everybody can mute and block. Rude names are filtered.
- Different versions of the game cannot get into the same room and are told why.
- Home network rooms still work without internet, now with a code and a list too.

### In the night
- A lost connection comes back by itself. Your place, stitches, air and suit are kept.
- Friends can join a night that is already running.
- When the host leaves, everybody sees how far the crew got instead of an error.
- Voice chat that gets quieter with distance. Mr. Hush hears it too.
- The host's computer checks everything that decides the night: how fast people move, what they can reach and how long work takes.
- The night fits one, two, three or four players: length, empty suits, how often Mr. Hush comes and how long he stays.
- Three levels: Calm, Normal and Hard.

### For making more maps
- **Monster Suit > Make a new map...** builds a small map that already works online. New maps and quests register themselves. See \`Docs/NEW-MAP.md\`.
`]]);
