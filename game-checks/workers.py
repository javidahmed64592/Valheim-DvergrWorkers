"""Beds that spawn workers, breaks, and a worker doing its job.

    devharness --profile Dev check game-checks/workers.py --use bin/Release/DvergrWorkers.dll
"""

import math
import time

from valheim_devharness.game import plain

MODS = ["DvergrWorkers"]

# Flat, open ground in the test world.
SITE = (-283, 283)
BED = "DW_RepairBed"
WALL = "woodwall"
LEFTOVERS = (BED, WALL)


def before_each(game):
    """Start at noon on open ground, unnoticed, without an earlier check's bed and worker."""
    game.console("tod 0.5")
    game.console("env Clear")
    game.cheat("god", True)
    game.cheat("ghost", True)
    if not game.state()["takesInput"]:
        game.press("Escape")
    game.wait_until(lambda: game.state()["takesInput"], "the windows to close")
    if math.dist(game.state()["position"][::2], SITE) > 50:
        game.console(f"goto {SITE[0]} {SITE[1]}")
        game.wait_until(lambda: arrived(game), "the character to arrive", timeout=60)
        # The ground takes a moment to load around it.
        time.sleep(5)
    for prefab in LEFTOVERS:
        for left in game.find(prefab, radius=60):
            game.remove(left)
    game.move([SITE[0], 600, SITE[1]])
    for worker in workers(game):
        game.remove(worker)


def arrived(game):
    """Whether the character is standing still at the site, after the teleport."""
    before = game.state()["position"]
    time.sleep(0.5)
    after = game.state()["position"]
    return math.dist(after[::2], SITE) < 5 and math.dist(before, after) < 0.01 and after[1] > 31


def workers(game):
    """The repair workers around."""
    return [thing for thing in game.find(radius=60) if thing["prefab"].startswith("DW_Repair") and "level" in thing]


def with_worker(game):
    """Put a repair worker's bed down and wait for its worker. Returns the bed."""
    bed = game.spawn(BED, distance=3)
    game.wait_until(lambda: workers(game), "the bed to spawn its worker", timeout=30)
    return bed


def check_bed_spawns_one_worker(game):
    """A bed spawns a worker of its role, only one, and shows what it's doing."""
    bed = with_worker(game)
    time.sleep(5)
    game.expect(len(workers(game)) == 1, f"one worker, not {len(workers(game))}")
    hover = plain(game.thing(bed)["hover"])
    game.expect("Repair" in hover, f"the bed to name its role: {hover}")


def check_break(game):
    """Shift+E on the bed sends the worker on a break, and again back to work."""
    bed = with_worker(game)
    for message, paused in (("break", True), ("back to work", False)):
        game.stand_by(bed)
        since = game.now()
        game.press("Shift+E")
        game.wait_for_message(message, since)
        game.wait_until(lambda paused=paused: bool(game.saved(bed, DW_Paused="bool")["DW_Paused"]) == paused, "the bed to save it")


def check_worker_repairs_a_wall(game):
    """The repair worker walks to a wall that a club damaged, and repairs it."""
    x, y, z = game.state()["position"]
    game.console("nocost on")
    take(game, "Hammer")
    game.wait_until(lambda: game.state()["piece"], "the hammer to be in hand")
    game.select(WALL)
    game.look_at([x - 3, y, z])
    time.sleep(0.5)
    game.controls.click("left")
    wall = game.wait_until(lambda: game.find(WALL), "the wall to be built")[0]
    take(game, "Club")
    game.stand_by(wall)
    time.sleep(1)
    game.controls.click("left")
    game.wait_until(lambda: game.thing(wall)["health"] < wall["maxHealth"], "the club to damage the wall")
    game.move([x, y + 1, z + 6])
    with_worker(game)
    game.wait_until(lambda: game.thing(wall)["health"] == wall["maxHealth"], "the worker to repair it", timeout=60)


def take(game, prefab):
    """Have an item in hand."""
    held = next((item for item in game.state()["inventory"] if item["prefab"] == prefab), None)
    if held is None:
        game.give(prefab, equip=True)
    elif not held["equipped"]:
        game.press(str(held["slot"][0] + 1))
