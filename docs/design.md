# Dvergr Workers: Design

What the mod is meant to be, how its parts fit together, and what was decided on the way. How each part works in detail is in the comments of its class.

## Aim

Dvergr that live at your base, take over its chores and help defend it, so that the base feels alive.

They should come across as members of a small community, not as machines: they walk to their work, hold their tools, sleep at night, and one day talk to each other and to you.

## How It Works

1. **A bed is a job** (`Beds/`). Each role has its own bed. Building one brings its Dvergr, which comes back when it dies and leaves when the bed is gone. Everything the worker does happens within a radius around the bed.
2. **A role** (`Core/WorkerRole.cs`) is an entry in `WorkerRoles` plus a subclass of `WorkerBrain`. Beds, prefabs and settings follow from it. `MachineTenderWorker` and `CollectorWorker` are shared bases for roles that look alike.
3. **Work comes in rounds** (`WorkerBrain`). During a round the mod steers the worker. In between it strolls around (`WorkerWander`), and when enemies come the game's own AI fights.
4. **Chests** (`Logistics/`): workers take from Worker Input Chests and bring to Worker Output Chests within their radius. `ChestUse` says which ones a role needs before it starts.
5. **Walking** (`Movement/`) uses the game's own paths. Places that can't be reached are left alone for a few minutes.
6. **Finding a worker** (`Finder/`): an arrow on the HUD and a trail on the ground.

### Keeping It Fast

A large job area is expensive, so nothing looks at all of it at once:

- `AreaSurvey` spreads a map of the ground over many frames.
- `SceneObjects` keeps lists of trees, machines and fires as they load, instead of searching the world.
- `WorkerPaths` counts what path searches cost. Searching for a way to a place that can't be reached is the most expensive thing a worker does.

## Saved Data

| Where | What |
|---|---|
| A bed, `DW_...` | Its ID, the worker's look and status, and whether it's on a break |
| A worker, `DW_...` | Its bed, home, status and whether it's asleep |
| A chest | Ordinary items |

Everyone needs the mod (`EveryoneMustHaveMod`), and the settings for the work come from the server. Only the owner of a bed runs its spawning, and others ask with the RPC `DW_SetPaused`.

A status is stored untranslated, as a token with its words (`Core/Text.cs`), so that every player reads it in their own language.

## Decisions

- **Players can't hurt workers**, and workers' attacks can't damage what players built. Enemies can still kill a worker.
- **Workers don't work at night** by default. They go to bed and sleep.
- **Each worker gets a random Dvergr look**, for variety.
- **Beds are made from the simplest bed in the game**, and players can't sleep in them. Chests cost the same as a reinforced chest.
- **Tools are free and never break.** They aren't real items to the player.
- **A worker waits when its input chest is empty or the output is full**, and the bed says why.
- **Items of one kind stay together.** A worker looks for a chest that already has the item, then an empty one, then any with room.
- **Workers feed each other.** A role may take from an output chest what a worker nearby produces (`Produces`). What nobody needs stays put. Workers that use the same item share it equally.
- **The farmer never tills.** You decide where the farm is.
- **`Shift+E` sends a worker on a break**, and it finishes its round first.
- **Roles are in alphabetical order** everywhere: the build menu, settings and README.
- **A worker whose bed is moved moves with it.**

## Good to Know

- The Dvergr and the player share a humanoid skeleton, so the player's clips play on a Dvergr. `WorkerAnimation` puts one in the Dvergr's melee attack. The Dvergr can't sleep, so `WorkerSleep` tips it onto its back.
- The first look keeps the prefab names of the first version, so that old worlds still load their workers. Never rename a worker, bed or chest prefab.
- In `Text.Of`, use the game's own tokens for items and pieces (`m_shared.m_name`, `Piece.m_name` or `Text.NameOf`) rather than prefab names.

## Planned

### One Bed and a Worker Menu

There will be a single worker bed. `Shift+E` on the bed or the worker opens a menu to pick its role, and to send it on a break.

- A role is never permanent, and changing it has to be easy at any time.
- The role is saved on the bed. The worker is replaced where it stands, with the same look, and what it carries isn't lost.
- The old beds leave the build menu but keep working, with the same menu.

### Social Life

- **Talking:** lines about the work while working, such as progress or an item that runs out. Otherwise lines about where they are: Dvergr come from the Mistlands, so other biomes are strange to them, with their weather and creatures. They notice players and workers nearby and greet them.
- **Emotes that fit the line:** `Wave`, `Cheer`, `Laugh 2`, `Shrug`, `Point` or `Thumbsup`, such as a wave for a greeting and a shrug at an empty chest.
- **Idle animations:** now and then an emote or sitting down (`Sitting idle`, `Player_Sit_Chair`), facing whoever they talk to.
- **Work animations** where a swing doesn't fit: `Forge`, `Cooking` and `Workbench`.
- **Real sleep:** `Laying Sleeping`, `Lie Down` or `Lie Down Divan`.

## Ideas, Not Planned

- Food chests, so that workers have to be kept supplied
- A hunter and a fisherman
