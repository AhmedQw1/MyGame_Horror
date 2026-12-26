# Last matinee, the art style of Monster Suit

A theater after closing. Real, worn things, painted by colored stage lights. Every map follows this page.

**The one-screenshot test:** gold lamp light against stage-blue dark, something deep red in the picture, and one thing that smiles.

## Palette

| Color | Code | Used for |
| --- | --- | --- |
| Lamp gold | `FFB36B` | Work lamps, everything warm and safe-looking |
| Pale teal | `9FE0D8` | Strip lights in corridors and side rooms |
| Curtain red | `B0182A` | Curtains, suits, the one thing to look at |
| Alarm red | `FF3B4E` | Emergency lamps, power off, danger |
| Stage blue | `7FA8FF` | Moonlight and everything that comes in from outside |
| Night blue | `173A5E` | The dark itself. Shadows lean to it and are never plain black |
| Brick red | `8E2A32` | Upper walls |
| Painted teal | `1F5560` | Lower walls, girders, green doors |
| Brass yellow | `D89A30` | Edges, handles, warning paint |

Each room has two of the wall colors and one accent. Paper, bare wood and skin keep their natural color.

## Materials

- Photographed surfaces, sharp and worn. No flat cartoon colors and no painted outlines.
- Nothing shines like metal. Only glass, water, wet dye and mirrors reflect clearly.
- Cloth is everywhere. Seams and stitches may show.

## Shapes

- Real things have real proportions: furniture, machines, tools, buildings, people.
- Only things the factory made are exaggerated: heads half again as big, smiles too wide, eyes too small.
- Mr. Hush is the reverse: tall, narrow, quiet colors, no smile.

## Characters, suits and screens

- Players wear dull work clothes with one strong band of their own color.
- Suits have one main color from the palette and one damaged part. No two suits in one room share a color.
- Menus are paper, tickets and stitched edges on near-black. Curtain red marks the choice, lamp gold marks what is good, alarm red only means danger.

## Lighting rules

1. Every light has a visible source.
2. Warm means people worked here, teal means passage, red means the power is gone.
3. One strong pool of light per room and dark between the pools. The way on is never the darkest spot.
4. With the power off, walls and door frames can still be seen without a flashlight.
5. Bounced light is baked once with the power on and once with it off. The flashlight, doors and moving things are lit live.
6. The editor and the built game show the same picture. A difference is a bug.

## In a new map

`Styles.cs` holds the palette, the lamp colors and the volume settings. `Factory.Volumes()` puts the object **Look** into a scene, and the **Intensity** slider on it says how much of the style that map shows: 1 on map 1, between 0.7 and 1 elsewhere. New surfaces get their palette color in `Styles.palette`, never in the material itself.
