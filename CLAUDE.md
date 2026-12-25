# Dvergr Workers

Dvergr workers help around your base and defend it when it is under attack.

A Valheim mod made with BepInEx, Harmony and Jotunn.

## Before you change something

- The standards and pitfalls for all the mods are in the [ModKit guide](https://github.com/javidahmed64592/Valheim-ModKit/tree/main/docs/source/guide), usually also next to this repository in `../Valheim-ModKit/docs/source/guide/`. Read `standards.rst` before adding code, and `pitfalls.rst` before touching multiplayer, saving, keys or screens.
- [docs/design.md](docs/design.md) says how this mod works and why. Keep it true when you change the mod.
- Look facts about the game up in its files (`modkit`, `../valheim-decompiled`) instead of guessing.

## Commands

```sh
dotnet build -c Release                               # Needs VALHEIM_DIR and BEPINEX_PROFILE_DIR
dotnet format --verify-no-changes                     # A build doesn't report every style error that CI does
dotnet test tests/Tests.csproj                        # Unit tests; they run without the game
devharness --profile Dev check game-checks/workers.py # Checks in the real game
```

The `ci-local` skill runs what CI runs.

## Rules

- Files that all mods share, such as `Core/SafePatcher.cs`, are changed in ModKit's `mod-template/` first. CI warns when a copy here differs.
- A patch class without `[Feature]` is core: if it fails, the whole mod turns off.
- Player-facing text is a token in `Translations/English.json`.
- Every change that players notice gets a line under `## Unreleased` in `CHANGELOG.md`.
- Never commit anything from the game: no assets, no decompiled code.
- Tokens start with `dw_`, or `piece_dw_` for pieces. Store a worker's status and notes untranslated, with `Text.Of`, and turn them into words only when shown, with `Text.Show`.
- Never rename a worker, bed or chest prefab: they would vanish from players' worlds.
- A new role is an entry in `WorkerRoles` and a subclass of `WorkerBrain`. Keep roles in alphabetical order everywhere, the README included.
- Never search the whole scene or job area in one frame. Use `SceneObjects` and `AreaSurvey`.
