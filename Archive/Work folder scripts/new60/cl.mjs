import fs from 'fs'; let t=fs.readFileSync('CHANGELOG.md','utf8').replace(/\r\n/g,'\n')
t=t.replace('# Changes\n\n',`# Changes

## 0.6.0 - 2026-12-29

Clear for somebody who has never played it. The rules, the jobs and Mr. Hush are not easier.

### Always know what to do
- One short line says the next step: what to do, and the number of the room. It fades away and comes back when something changes.
- "DONE" and a sound tell the whole crew when a step has worked, whoever did it.
- With friends everybody gets a different part of the job. The list shows who carries what, who looks for what, and who hangs where.
- Every new job begins with one plain sentence about what to do.

### Finding the way
- The work order (Tab) is new: the step, the room, how it is done, a map, a small picture, the whole list, and the story last.
- A live factory map hangs in the break room. The room of the job turns red.
- The sign of a room appears the first time you go in. The numbers are the ones over the doors.
- For things you have to search, the game names the room and not the spot. On Hard it names three rooms, and one is right.
- Holding Tab no longer marks the exact place. When the crew is lost for a while there is a reminder first, then the explanation, then a soft mark. Not on Hard.

### Mr. Hush and the suit
- The screen says when he sees something, checks you, hunts you, believes you, or has lost you.
- Each of his warnings is explained once, the first time it happens. His strange moments are not explained.
- Stitches are easy to count, and it says what happens at zero.
- On the hook you read at once how to break free, and that a friend can cut you down for free.

### Beginning and end
- New radio lines on the drive explain the night. Whoever skips the drive hears a short version in the yard.
- The first lesson teaches one thing at a time and lets you try the suit and the air safely. You can skip it, and play it again from the menu.
- The way out is a job with clear steps, and it says who is not in the car yet.
- Warnings at four, at five and shortly before six.
- The show and the small quests are marked as optional.

### Also
- Hints are on by default on Normal, and are switched on once for everybody who already has the game. You can switch them off.
- Captions and color names on the dye pipes are on by default.
- One line about each difficulty, and a tip to begin with Easy.
- "How a night works" has five new cards.

`); fs.writeFileSync('CHANGELOG.md',t)
