[![CI](https://img.shields.io/github/actions/workflow/status/javidahmed64592/valheim-dvergrworkers/ci.yml?branch=main&style=flat-square&label=CI&logo=github)](https://github.com/javidahmed64592/valheim-dvergrworkers/actions/workflows/ci.yml)
[![Package](https://img.shields.io/github/actions/workflow/status/javidahmed64592/valheim-dvergrworkers/package.yml?branch=main&style=flat-square&label=Package&logo=github)](https://github.com/javidahmed64592/valheim-dvergrworkers/actions/workflows/package.yml)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](https://opensource.org/licenses/MIT)

# DvergrWorkers

![Workers](https://github.com/javidahmed64592/Valheim-DvergrWorkers/raw/main/images/game_screenshot_0.png)

Dvergr workers help around your base and defend it when it is under attack:

- **Barley Worker** - feeds windmills with barley and collects the flour.
- **Beekeeper Worker** - collects honey from beehives.
- **Blacksmith Worker** - manages smelters, kilns, and blast furnaces.
- **Eitr Worker** - feeds eitr refineries with sap and soft tissue and collects the eitr.
- **Farmer Worker** - harvests crops and plants your tilled soil.
- **Flax Worker** - feeds spinning wheels with flax and collects the linen thread.
- **Frost Worker** - keeps frigid kilns fed with ice, fuels frost foundries with the liquid frost, and casts the moulds you prepare.
- **Mead Worker** - fills fermenters with mead bases and collects the mead.
- **Refueler Worker** - keeps torches, fires, braziers, stone ovens, hot tubs, and shield generators topped up with fuel.
- **Repair Worker** - fixes damaged structures around the base.
- **Tree Farmer Worker** - plants trees from seeds.
- **Woodcutter Worker** - fells trees and collects wood.

## Workers in Action

To test the productivity and coordination of the workers, I set up a small base in the Plains with various structures and chests for each type of worker.

![Base 1](https://github.com/javidahmed64592/Valheim-DvergrWorkers/raw/main/images/game_screenshot_1.png)
![Base 2](https://github.com/javidahmed64592/Valheim-DvergrWorkers/raw/main/images/game_screenshot_2.png)

I gave them a handful of seeds and plantable crops, along with some copper ore.
I then sat back and watched as the workers went about their tasks.

![Input Chest 1](https://github.com/javidahmed64592/Valheim-DvergrWorkers/raw/main/images/game_screenshot_3.png)

After a few rounds of work, the workers had become fully self sufficient.
The initial progress was slow, but as they gathered more resources and completed more tasks, they became more efficient and filled their chests whilst sustaining their own job needs.

![Output Chest 1](https://github.com/javidahmed64592/Valheim-DvergrWorkers/raw/main/images/game_screenshot_4.png)
![Output Chest 2](https://github.com/javidahmed64592/Valheim-DvergrWorkers/raw/main/images/game_screenshot_5.png)

## How It Works

Dvergr workers each have a job to do around the base.
They have designated beds that serve as their spawning point and their work area.
They use chests for storing resources and materials needed for their tasks.
They even fend off enemies attacking the base!
Players cannot hurt them, and at night they go to bed and sleep instead of working.

### Roles

Each job loop:

- **Barley Worker** - keeps windmills within its work area fed with barley from the input chest, collects the flour, and delivers it to the output chests.
- **Beekeeper Worker** - collects the honey from beehives within its work area and delivers it to the output chests.
- **Blacksmith Worker** - adds wood to kilns, refuels smelters and blast furnaces before adding ores/scrap to them, collects the finished products and delivers them to the output chests.
- **Eitr Worker** - taps sap extractors within its work area, keeps eitr refineries fed with that sap and the sap and soft tissue from the input chest (spare sap goes to a chest), collects the eitr, and delivers it to the output chests.
- **Farmer Worker** - harvests ripe crops growing on tilled soil and plants every free tilled spot within its work area.
  It never tills, so you decide where the farm is.
  It plants seeds from the input chest, spreading crops evenly, and plants raw ingredients (carrots, turnips...) to make more seeds when a crop's seeds run low.
  Each crop is only planted in the biome it grows in, and tree seeds are ignored.
  Crops go to the output chests and seeds back to the input chest.
- **Flax Worker** - keeps spinning wheels within its work area fed with flax from the input chest, collects the linen thread, and delivers it to the output chests.
- **Frost Worker** - keeps frigid kilns within its work area topped up with ice from the input chest and collects the liquid frost.
  It then tends the frost foundries: it takes out finished gear, tops up their liquid frost (what the kilns just made first, then what is in the chests), and puts in a mould you have prepared from the input chest.
  The gear names you as its crafter, as if you had cast it yourself.
  Gear and spare liquid frost go to the output chests, and moulds that did not fit go back to the input chest.
- **Mead Worker** - taps fermenters within its work area when the mead is ready, puts a mead base from the input chest into each empty one, and delivers the mead to the output chests.
  Like you, it only fills fermenters under a roof.
- **Refueler Worker** - tops up the torches, fires, braziers, stone ovens, hot tubs, and shield generators you have built with resin, coal, wood, greydwarf eyes, guck, and bone fragments from the input chest, returning any spare fuel afterwards.
- **Repair Worker** - finds all damaged pieces within its work area and repairs them.
- **Tree Farmer Worker** - plants tree saplings from the seeds, cones, and acorns in the input chest on suitable ground within its work area.
  It plants species evenly, only where each grows, keeps well clear of buildings and farmland, and stops once the area holds a configurable number of trees.
  The woodcutter collects the seeds that felled trees drop, so the two keep a forest going.
- **Woodcutter Worker** - fells trees, chops logs, clears leftover stumps, and collects wood, resin and feathers within its work area.

### Beds

Each role has a buildable bed that spawns the corresponding worker.
The worker will perform its tasks automatically within its designated area (a configurable radius around its bed).
Workers will respawn if they die as long as their bed remains intact, and destroying the bed will despawn the worker.
The bed's hover text indicates the worker's status (e.g., idle, working, resting, or waiting for resources) and which way the worker is from the bed (e.g., "23 m north-east, 4 m above").

**Taking a break:** press **Shift+E** on a worker's bed, or on the worker itself, to send it on a break.
It finishes the round it is on, then starts no new ones (handy when the chests are filling with things you do not need right now) while still strolling about, sleeping at night and defending the base.
Press **Shift+E** again to send it back to work.

**Finding a worker:** press **E** on a worker's bed to be shown the way to it.

### Chests

The workers use the Worker Input Chest and Worker Output Chest (buildable, same cost as the reinforced chest) to store and retrieve materials needed for their tasks.
These chests must be within the worker's job radius to be used.
Currently, the workers share input and output chests within their job radius.

When a worker deposits an item, it first looks for a chest that already holds that item, even if it is further away.
If no chest does, it starts a new category in an empty chest, and only then uses the nearest chest with room.
Workers deposit one kind of item at a time, so different items do not get mixed together.
This keeps your chests organised.

Workers that need chests will not begin their jobs until they are built within the job radius.
If the output chests are full, the worker stops and the bed's hover text says so.

Workers also tidy up and use items lying on the ground, so you do not always have to visit the input chest:

- Machine workers (blacksmith, barley, flax, eitr and frost) use input items dropped right next to one of their machines, e.g. ore beside a smelter.
- The refueler uses fuel dropped right next to the fire it is refuelling.
- The tree farmer picks up tree seeds, cones and acorns lying near somewhere it would plant a tree, plants as many as it can close to where they lay, and returns the rest to the input chest.

Workers also pass items along to each other.
If another worker nearby makes an item, a worker that needs it will take it from the output chests.
Items no worker produces are never taken from output chests, so your finished goods stay put.
When several workers use the same item, they split the stock of it equally rather than one taking it all.
For example, the farmer can keep replanting barley while the barley worker mills the rest.

| Role               | Input Chest | Output Chest |
| ------------------ | ----------- | ------------ |
| Barley Worker      | ✅          | ✅           |
| Beekeeper Worker   | ❌          | ✅           |
| Blacksmith Worker  | ✅          | ✅           |
| Eitr Worker        | ✅          | ✅           |
| Farmer Worker      | ✅          | ✅           |
| Flax Worker        | ✅          | ✅           |
| Frost Worker       | ✅          | ✅           |
| Mead Worker        | ✅          | ✅           |
| Refueler Worker    | ✅          | ❌           |
| Repair Worker      | ❌          | ❌           |
| Tree Farmer Worker | ✅          | ❌           |
| Woodcutter Worker  | ❌          | ✅           |

## Configuration

Settings are in the BepInEx config file `javidahmed64592.dvergrworkers.cfg`.
Settings marked "(Synced with server)" use the server's values when the server has the mod installed.
Changes saved to the file apply straight away, in game or on a server; a server sends its synced settings to every player. A worker's inventory size (`InventoryWidth`, `InventoryHeight`) changes when the game restarts.
`DisabledFeatures` under `[Debug]` is for testing: it turns parts of the mod off by name. Leave it empty to play normally.

## Compatibility

- Mods that change Dvergr behaviour, beds, or the machines workers tend (smelters, kilns, windmills, spinning wheels, eitr refineries, frigid kilns, frost foundries, fermenters, beehives, fires) may change how workers behave.
- Mods that automatically move items in and out of chests may take items from worker chests before the workers do.
- If a game update breaks part of the mod, that part turns off on its own and the log says which one; the rest keeps working.
- This mod has not been tested with a gamepad, only with keyboard and mouse.

## Uninstalling

Worker beds, worker chests and the workers themselves disappear from the world when the mod is removed, along with anything stored in the chests and the workers' own inventories.
Empty the worker chests and deconstruct the beds and chests first to get their materials back.

## Known Limitations

- Workers use the player's swing animations for their tools, but these are not adjusted for the Dvergrs so they may look slightly off or unnatural.
- Occasionally workers may get stuck or be prevented from reaching their work stations.
  If a worker cannot quite get close enough to a target, it will work from a little further away than its normal reach.
  Clear pathing around the base minimises how often this happens!

## Roadmap

Social behaviour such as chatting and greeting players, and smarter inventory management for workers.

## License

This project is licensed under the MIT License - see the [LICENSE](https://github.com/javidahmed64592/Valheim-DvergrWorkers/blob/main/LICENSE) file for details.
