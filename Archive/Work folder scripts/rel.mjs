import fs from 'fs';
const r1=`The first version, with the first complete map: **The Costume Works**.

- A drive through the forest to the factory, and the car is also the way out
- 12 rooms on two floors, six kinds of work orders with random codes and places
- Mr. Hush, who arrives on the overhead rail, searches, chases and inspects
- Monster suits with limited air, lockers to hide in, empty suits that walk around
- 1 to 4 players on a home network
- Four graphics levels, settings for sound, controls and gameplay

All changes: [CHANGELOG.md](https://github.com/AhmedQw1/MyGame_Horror/blob/v0.1.0/CHANGELOG.md)`;
const r2=`**Playing together over the internet, and a cleaned-up first map.**

### Online co-op
- Open a room and send its six-character code. No open ports, no VPN app
- Private and public rooms, 1 to 4 players, three levels: Calm, Normal and Hard
- A lost connection comes back by itself, and friends can join a running night
- Voice chat that gets quieter with distance. Mr. Hush hears it too
- The night fits the number of players

### The Costume Works
- Every room, the yard and the drive checked and corrected: nothing floats, cuts into each other or blocks a way
- No more edge of the map behind the car, and no gaps along the industrial street
- Cleaner light and easier to read signs

### Not tested yet
- Separate computers in separate homes, and real microphones between them

All changes: [CHANGELOG.md](https://github.com/AhmedQw1/MyGame_Horror/blob/v0.2.0/CHANGELOG.md)`;
const u=(tag,title,body)=>'https://github.com/AhmedQw1/MyGame_Horror/releases/new?tag='+tag+'&title='+encodeURIComponent(title)+'&body='+encodeURIComponent(body).replace(/\(/g,'%28').replace(/\)/g,'%29').replace(/\*/g,'%2A');
fs.writeFileSync('rel1.txt',u('v0.1.0','Monster Suit 0.1.0: The Costume Works',r1));fs.writeFileSync('rel2.txt',u('v0.2.0','Monster Suit 0.2.0: Online co-op',r2));console.log(fs.readFileSync('rel1.txt','utf8').length,fs.readFileSync('rel2.txt','utf8').length);
