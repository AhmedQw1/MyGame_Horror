# Adding a map, a quest or a monster

Everything here works alone and online, for one to four players, for people who come in late and for people who drop out and come back.
You do not write any network code for a normal map.

## A new map in five minutes

1. In Unity open **Monster Suit > Make a new map...**, type a name and press **Make it**.
2. Press Play. You are alone in a small building that already works: doors, lockers, the rail, Mr. Hush, empty suits, three orders and a way out.
3. Start the game from the menu. The map is in the list of the room, and friends can join it.

Now change the building into yours. These are the parts:

| Object | What it is for |
| --- | --- |
| `Resources/Maps/<name>` (map card) | Title, text and picture for the menu, how many players it is for. **Never change the id** once people have the map. |
| `Night` with `GameDirector` | Runs the night. Needs four `starts`, four `hooks`, the `stations` where empty suits work, and the player prefab. |
| `Night` with `MapPlan` | The rooms (used for "where am I" and for lamps), the corners of the rail, and where it lets people down. Select it to see the lines. |
| `Level` | Everything you see. Things people bump into need a collider. |
| `Walkable floor` | Where monsters can walk. It is worked out when the map is made. If you move walls, make it again. |

To hide a map from players while you work on it, tick **hidden** on its card.

## A new quest without code

Add an empty object with a `NetworkObject` and a `ChoreOrder`. Fill in title, reason and tip, then the list of chores:

* **text** is the line on the clipboard, **prompt** is what you see at the place.
* **places**: put a `Job` on every spot where it could be. The game picks some of them by chance.
* **one, two, three, four**: at how many places it has to be done for that many players.
* **appear / vanish**: objects that show up or go away when it is done.
* **turn**: First, Middle or Last. **least / most**: for which crews it may be picked.

That is all. The night finds it by itself, puts it on the clipboard and shows it to everybody.
For the way out use `WalkOutOrder`, or `ExitOrder` with a car.

## A new quest with code

Inherit from `WorkOrder`. Three rules make it work online:

1. **Only the server changes things.** `Begin`, `JobUse` and `JobHold` already run there.
2. **What others have to see goes into a `NetworkVariable`.** Then late players see it too. Use an Rpc only for sounds and flashes.
3. **Never count players.** Ask `Rules`, for example `Rules.By(3, 4, 5, 6)` for one, two, three and four players.

```csharp
public class BellOrder : WorkOrder
{
    public readonly NetworkVariable<int> Rung = new NetworkVariable<int>();
    int Need => Rules.By(2, 3, 4, 5);
    public override void Lines(List<Line> l) => l.Add(new Line("Ring the bells  " + Rung.Value + " of " + Need, Done.Value));
    public override string JobPrompt(int id, PlayerAvatar who) => "Ring the bell";
    public override float JobTime(int id) => 1.5f;
    public override void JobUse(int id, PlayerAvatar who) { Rung.Value++; G.ServerNoise(who.Chest, 25f); if (Rung.Value >= Need) Finish(); }
}
```

## A new monster

Inherit from `Monster` and write `Away`, `Angry`, `ServerCome` and `ServerSendAway`. `Hush` is the example.
Call `G.ServerLeft(this)` when it has left the building. The director decides when it comes and how long it stays,
and the players, the doors, the screens and the voice chat already know every monster.
To catch somebody call `player.ServerCatch(reason, this)`.

## Numbers that depend on the crew

They are all in `Scripts/Online/Rules.cs`: length of the night, number of orders, empty suits, how often he comes, how long he stays.
One value each for one, two, three and four players, and one for Calm, Normal and Hard.

## Before you give it to friends

* Both of you need the same export. The game checks this and says so when it differs.
* Raise `Stamp.Protocol` when you change what the computers send to each other.
* The scripted tests start several copies of the game on one computer: see `AutoTest.Crew.cs`, for example
  `MonsterSuit.exe -msdo "open lan map my-map; wait players 2; start; wait night; bot; wait over 600; leave"`.
