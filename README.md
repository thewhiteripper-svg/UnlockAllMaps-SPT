# UnlockAllMaps (SPT 5.0)

A small server-only SPT 5.0.x mod that removes the story ("tour") lock from
locations, restoring the SPT 4.x default where maps are selectable from the
start.

What it changes (in the server's in-memory location table, so it applies to
every profile and every new character without touching saves):

- Clears `LockedByQuest` and `HiddenWhenLockedByQuest` on every location that
  has them set (Customs, Factory, Woods, Shoreline, Reserve, Lighthouse,
  Streets of Tarkov, The Lab, Icebreaker, etc.).

What it deliberately leaves alone:

- `AccessKeys` / `AccessKeysPvE` — keycard and item requirements (The Lab,
  Labyrinth, Icebreaker) still apply.
- `Locked`, `Enabled`, `RequiredPlayerLevelMin` / `RequiredPlayerLevelMax`,
  `MinPlayerLvlAccessKeys` — hard locks, disabled maps and level prerequisites
  behave exactly as in SPT 4.x.

No client plugin is required. The unlock runs at `OnLoadOrder.PostLoad`, before
mods like MOAR snapshot location bases at `PostLoad + 1`, so their snapshot
keeps the story locks cleared across wave rebuilds.

## Build

```powershell
dotnet build Q:\SPT\projects\UnlockAllMaps\UnlockAllMaps.csproj -c Release
```

The build copies the DLL to `SPT_Runtime\user\mods\TheWhiteRipper-UnlockAllMaps\`
and creates `ReleaseZip\TheWhiteRipper-UnlockAllMaps-1.0.0.zip` in Release.
Use `-p:CopyToGame=false` to skip installing into the game folder.
