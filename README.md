# Monster Suit

A co-op horror game for 1 to 4 players, made in Unity 6.

You are a small crew that takes jobs in places nobody else wants to enter. The first job is a night shift at Hollow & Sons, a closed factory for monster costumes that was built around a theater. Merry, the giant head in the sewing hall, is glad to have you. Mr. Hush, on the overhead rail, is not. Finish the work orders, get back to your car, and leave before six in the morning.

![The first look at the factory, with Merry on the roof](Docs/Pictures/factory.jpg)

| | |
|---|---|
| ![Merry Gas, the closed station on the forest road](Docs/Pictures/car.jpg) | ![Driving to the factory](Docs/Pictures/drive.jpg) |
| ![Merry in the sewing hall](Docs/Pictures/merry.jpg) | ![The show on the stage](Docs/Pictures/show.jpg) |
| ![A parade of empty suits](Docs/Pictures/parade.jpg) | ![The audience in the theater](Docs/Pictures/theater.jpg) |

## How a night works

1. **The drive.** One player drives through the forest, picked at random when you play with friends. The others look around, lean and use their flashlights.
2. **The factory.** Everybody takes a monster suit from the car. Merry is blind, and as long as he is, the house stays dark. So the first job is always to give him his eyes and his nose back. After that you get random jobs out of ten: copy poses on the stage in the dress rehearsal, find a customer's head in the hill of heads, wake up the last parade float, bring lost coats to the counter, and more. All of them can be done alone. A line on the screen always says the next step and the number of the room, and the work order (Tab) has a map. The numbers are on the door signs.
3. **The show.** This one is optional. Once a night Merry calls everybody to the stage. Follow your light, freeze when the music stops and bow at the end, and he mends one of your stitches. Or stay away and work while the building is empty.
4. **Mr. Hush.** He arrives on the rail, so you hear his hooks first. He hears you too: running carries far, walking a little, crouching almost not at all. In your suit he thinks you belong there, but your air runs out and you cannot work or run. Stand completely still when he inspects you, or hide in a locker before he sees you. When he is not hunting he is not quite right either: he may stand too still, drag a foot, watch you from far away, or stroke a costume when he thinks he is alone.
5. **Getting caught.** He hangs you on a hook. A friend can cut you down, or you tear yourself loose. A friend costs nothing, tearing loose costs one stitch. You have three on Normal, and at zero you are out for the night.
6. **The way out.** Pull the lever at the loading dock (room 9), hide while the big door opens, get everybody into the car, start the engine and drive. The night is won if at least one player gets out.

No two nights are the same. Suits dance behind your back, furniture gets ideas, and about one night in five something is very wrong from the start. Twelve golden buttons are hidden for collectors.

## Controls

| Action | Keyboard | Gamepad |
|---|---|---|
| Walk, drive, lean in the car | W A S D | Left stick |
| Run | Left Shift | Left stick press |
| Crouch | Left Ctrl | East button |
| Jump | Space | South button |
| Use, hold to work, horn | E | West button |
| Suit on or off | G | North button |
| Flashlight | F | D-pad up |
| Work order | Tab | D-pad down |
| Put down | Q | D-pad right |
| Talk (hold) | V | Left shoulder |
| Pause | Esc | Start |

All keys can be changed in the settings.

## Playing with friends

1. One player picks **Play with friends** and opens a room. Private rooms can only be found with their code, public rooms are also shown in a list.
2. Send the six-character code or the copied invitation to your friends. They type or paste it and press **Join**.
3. Everybody picks a name and a colour and presses **Ready**. The host chooses the map, how hard the night is, and how many players fit in.

Nobody has to open a port or install a VPN. The game uses a relay of Unity, so players never see each other's address. Without internet the room opens in your home network instead. If a network only lets web pages through, or loses much on the way, the game notices it and connects in a way that still works.

- **Somebody drops out:** the game brings them back by itself. Their place, their stitches and their suit are kept.
- **Somebody comes late:** they can join a running night, unless the host switched that off.
- **The host leaves:** the night ends for everybody, with a page that shows how far you got. The night lives on the host's computer.
- **Voice:** hold V. Friends hear you if they are close, and so does Mr. Hush. You can change it to always on, or off.
- **Trouble with someone:** mute or block them in the list of players. The host can remove them.

Everybody needs the same version of the game. If it differs, the game says so before you get in.

## Opening the project

You need:

- [Unity 6000.7.1f1](https://unity.com/releases/editor/archive) with Windows Build Support
- [Git](https://git-scm.com/) with [Git LFS](https://git-lfs.com/). Models, pictures and sounds are stored with LFS.

```
git lfs install
git clone https://github.com/AhmedQw1/MyGame_Horror.git
```

Do not use **Download ZIP** on GitHub. Depending on the repository settings it can contain small placeholder files instead of the models and sounds.

Open the folder in Unity Hub. The first start takes a while because Unity imports everything. Then open `Assets/MonsterSuit/Scenes/Menu.unity` and press Play. To skip the menu, press Play inside `Map01_CostumeWorks.unity`.

To export the game, use **Monster Suit > Build the game for Windows**.

To make a new version for players, raise the version in **Edit > Project Settings > Player** and use **Monster Suit > Make the game and its installer**. It puts the game into `Builds/Monster Suit <version>` and one file, `MonsterSuitSetup-<version>.exe`, beside it. `Installer/Make installer.bat` packs the newest game that is already in `Builds`. Both need [Inno Setup](https://jrsoftware.org/inno-setup/downloads), which is free.

> **Careful:** **Monster Suit > Rebuild the Costume Works** builds the map again from the scripts and overwrites everything that was moved by hand. **Monster Suit > Check the Costume Works** lists what floats, overlaps, blocks a way or has the wrong size.

## Where things are

| Folder | What is inside |
|---|---|
| `Assets/MonsterSuit/Scenes` | The menu and the map |
| `Assets/MonsterSuit/Scripts` | The game code |
| `Installer` | The script that packs the game into one file |
| `Assets/MonsterSuit/Editor` | The code that builds the map |
| `Assets/MonsterSuit/Art`, `Audio` | Models, textures, signs and sounds |
| `Assets/MonsterSuit/Settings` | Graphics levels and baked light |
| `ArtSource` | The Blender and sound scripts that made the art. They are kept as a record and need the original downloads to run again |

**Your own map:** use **Monster Suit > Make a new map...** and read [Docs/NEW-MAP.md](Docs/NEW-MAP.md). A new map or quest works online by itself.

Good files to start with: `GameDirector.cs` runs the night, `Hush.cs` is the monster, `Hush.Odd.cs` is what is wrong with him (how often it happens: in Unity, Monster Suit > Mr. Hush's habits), `PlayerAvatar.cs` is the player, `Arrival.cs` with `Van.cs` is the drive, and the folder `Online` holds the room, the connection, the voice and the rules for each crew size.

## Speed

Average frames per second at 1080p on a laptop with a GTX 1650 Max-Q:

| | Low | Medium | High | Ultra |
|---|---|---|---|---|
| In the factory | 92 | 80 | 64 | 44 |
| On the forest road (limited to 60) | 60 | 59 | 57 | 25 |

The game picks a level by itself. Ultra runs on this card, but it is meant for a stronger one.

## What is planned

- More maps, each one a new job for the same crew
- Tuning of fear, difficulty and sound after more people have played

Finished changes are in [CHANGELOG.md](CHANGELOG.md).

## Licence and credits

The game is **not** open source. The code and the original art are copyright AhmedQw1, all rights reserved. See [LICENSE](LICENSE).

It also uses free models, textures, sounds and fonts by other people, which keep their own licences. They are listed in [CREDITS.md](CREDITS.md).
