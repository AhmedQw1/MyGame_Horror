# Changes

## 0.2.0 - not released yet

**Playing together over the internet.**

### Rooms
- Open a room and send its six-character code. No open ports and no VPN app needed.
- Private rooms, and public rooms in a list. The host chooses 1 to 4 places, the map and how hard the night is.
- Names, colours, ready button, and the connection of every player.
- The host can remove players. Everybody can mute and block. Rude names are filtered.
- Different versions of the game cannot get into the same room and are told why.
- Home network rooms still work without internet, now with a code and a list too.
- The game measures the internet line first. On a line that loses much, or in a network that only lets web pages through, it connects like a web page does.

### In the night
- A lost connection comes back by itself. Your place, stitches, air and suit are kept.
- Friends can join a night that is already running.
- When the host leaves, everybody sees how far the crew got instead of an error.
- Voice chat that gets quieter with distance. Mr. Hush hears it too.
- The host's computer checks everything that decides the night: how fast people move, what they can reach and how long work takes.
- The night fits one, two, three or four players: length, empty suits, how often Mr. Hush comes and how long he stays.
- Three levels: Calm, Normal and Hard.

### Consistency pass on the Costume Works
- Every room, the yard and the drive were checked by a new automatic check. The old map had 193 places to look at: things that floated, cut into each other, hung on the wrong wall, or could be walked through. They are fixed, or listed with the reason why they are right.
- The road no longer ends behind the van. A fallen fir closes it, the van cannot reverse past it, and the ground goes on into hills and rows of far trees.
- The gaps along the industrial street are closed with halls, yard walls, fences and stacked containers.
- Light no longer leaks along the walls, and the bright patches on walls and ceilings are gone.
- Small print on signs and posters is larger and darker.

### Small things
- Menu pictures stay sharp on the Low preset. The big order title no longer shines through the pause page.

### Not tested yet
- Separate computers in separate homes, and real microphones between them. All tests ran several copies of the game on one computer, the internet ones through the real relay.

### For making more maps
- **Monster Suit > Check the Costume Works** lists what floats, overlaps, has the wrong size, blocks a way or hides an item. It also runs at the end of every rebuild.
- **Monster Suit > Make a new map...** builds a small map that already works online. New maps and quests register themselves. See `Docs/NEW-MAP.md`.

## 0.1.0 - 2026-12-23

The first version on GitHub, with the first complete map: **The Costume Works**.

### The arrival by car
- A short film shot, then a first-person drive through the forest to the factory. The driver is random when you play with friends.
- Friends in the car can look around, lean and use their flashlights.
- The car is also the way out. Start the engine and drive away before Mr. Hush pulls you out.
- First pieces of the story on the radio, on the job sheet and at the end of the night.

### The factory
- 12 rooms on two floors, a yard, a closed industrial street and a forest road.
- Six kinds of work orders with random codes, colours, loads and places.
- Mr. Hush: arrives on the rail, searches, chases and inspects people in suits.
- Monster suits with limited air, lockers to hide in, empty suits that walk around.
- A first lesson that teaches the rules, one step at a time.

### Players, menus and speed
- 1 to 4 players with the same abilities, on a home network or through a VPN app.
- New player body with a colour for every player. The flashlight is visible in the hand, in the shadow and for friends.
- New menus and settings for graphics, sound, controls and gameplay, and four graphics levels.

### Fixed
- Mr. Hush froze on the spot if he saw somebody while he was still on his rail.
- Mr. Hush could open a locker by chance although it was meant to be safe.
- Lamps, headlights and the dashboard lost their glow in the Unity editor after somebody selected them and saved.
- Stairs that led straight into a wall, and many floating or overlapping objects.
