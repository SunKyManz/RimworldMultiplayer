# Local setup (this machine only, not committed)

## Running two instances
- Game: `$Rimworld_Path/RimWorld` (Steam install, RimWorld 1.7).
- Host: launched normally; uses the default save data folder.
- Second client: `XDG_CONFIG_HOME=~/RimWorldClient2/xdg $Rimworld_Path/RimWorld -savedatafolder=~/RimWorldClient2`, connect to `127.0.0.1`.
- The `rimworld-mp-commands` mod (`~/.claude/mods/rimworld-mp-commands`) wraps these: `/rw`, `/rw-both`, `/rw-log`, `/rw-log2`, `/rw-logs`.

## Game logs
- Host: `~/.config/unity3d/Ludeon Studios/RimWorld by Ludeon Studios/Logs/Player.log` (previous run: `Player-prev.log` beside it).
- Second client: `~/RimWorldClient2/xdg/unity3d/Ludeon Studios/RimWorld by Ludeon Studios/Logs/Player.log`.
- The game always logs under `$XDG_CONFIG_HOME/unity3d/...` and has no log-path option, which is why the second client gets its own `XDG_CONFIG_HOME`. Without it, both instances share one file and the second rotates the host's log away.
- Known noise: the WhileYoureUp mod throws Harmony/settings errors at startup on 1.7, unrelated to Multiplayer.

## Build
- .NET SDK 10.0.302 in `~/.dotnet` (via `.envrc`): `dotnet build Source/Client/Multiplayer.csproj -c Release`.
