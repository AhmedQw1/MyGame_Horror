# Monster Suit

A co-op horror game for 1 to 4 players, made in Unity 6.

You are a small crew that takes jobs in places nobody else wants to enter. The first job is a night shift at Hollow & Sons, a closed monster costume factory. Finish the work orders, get back to your car, and leave before six in the morning. Something on the overhead rail is working there too.

![The main menu](Docs/Pictures/menu.jpg)

| | |
|---|---|
| ![The car on the forest road](Docs/Pictures/car.jpg) | ![Driving to the factory](Docs/Pictures/drive.jpg) |
| ![Mr. Hush in the sewing hall](Docs/Pictures/mr-hush.jpg) | ![Empty suits on the rail](Docs/Pictures/sewing-hall.jpg) |
| ![The furnace](Docs/Pictures/furnace.jpg) | ![A work order](Docs/Pictures/work-order.jpg) |

## How a night works

1. **The drive.** One player drives through the forest, picked at random when you play with friends. The others look around, lean and use their flashlights.
2. **The factory.** Everybody takes a monster suit from the car. The first order is always to bring the power back. After that you get three random orders out of five.
3. **Mr. Hush.** He arrives on the rail, so you hear his hooks first. In your suit he thinks you belong there, but your air runs out and you cannot work or run. Stand completely still when he inspects you, or hide in a locker before he sees you.
4. **Getting caught.** He hangs you on a hook. A friend can cut you down, or you tear yourself loose. After three tears you are out of the night.
5. **The way out.** Open the big door, get everybody into the car, start the engine and drive. The night is won if at least one player gets out.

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
| Pause | Esc | Start |

All keys can be changed in the settings.

## Playing with friends

One player hosts, the others join with the host's IP address (port 7777, UDP). This works on the same home network, or through an app such as Radmin VPN or Hamachi. Joining over the internet with a code is planned.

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

> **Careful:** **Monster Suit > Rebuild the Costume Works** builds the map again from the scripts and overwrites everything that was moved by hand.

## Where things are

| Folder | What is inside |
|---|---|
| `Assets/MonsterSuit/Scenes` | The menu and the map |
| `Assets/MonsterSuit/Scripts` | The game code |
| `Assets/MonsterSuit/Editor` | The code that builds the map |
| `Assets/MonsterSuit/Art`, `Audio` | Models, textures, signs and sounds |
| `Assets/MonsterSuit/Settings` | Graphics levels and baked light |
| `ArtSource` | The Blender and sound scripts that made the art. They are kept as a record and need the original downloads to run again |

Good files to start with: `GameDirector.cs` runs the night, `Hush.cs` is the monster, `PlayerAvatar.cs` is the player, and `Arrival.cs` with `Van.cs` is the drive.

## Speed

Average frames per second at 1080p on a laptop with a GTX 1650 Max-Q:

| | Low | Medium | High | Ultra |
|---|---|---|---|---|
| In the factory | 111 | 95 | 70 | 19 |
| On the forest road | 105 | 90 | 65 | 15 |

The game picks a level by itself. Ultra needs a stronger card than this one.

## What is planned

- Joining over the internet with a code
- Voice chat
- More maps, each one a new job for the same crew
- Tuning of fear, difficulty and sound after more people have played

Finished changes are in [CHANGELOG.md](CHANGELOG.md).

## Licence and credits

The game is **not** open source. The code and the original art are copyright AhmedQw1, all rights reserved. See [LICENSE](LICENSE).

It also uses free models, textures, sounds and fonts by other people, which keep their own licences. They are listed in [CREDITS.md](CREDITS.md).
