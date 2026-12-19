# Valheim Extension Range

[Español](README.es.md)

A BepInEx mod for Valheim that shows how far a crafting station reaches while you place one of its improvements. It is made for improvements that go on another floor, such as a basement under the forge, where you cannot tell whether the piece will still count.

The mod is client only. It draws lines on your screen and sends nothing over the network. The server does not need it, and players without it notice nothing.

Built against Valheim 1.0.32 and BepInExPack Valheim 5.4.23. It has not been play-tested yet. Please [open an issue](../../issues) if something looks wrong.

## What it shows

Hold the hammer and select an improvement for any station: workbench, forge, cauldron, artisan table, black forge, galdr table, and so on. The nearest station of that type gets:

- **A thick ring.** The area where the improvement connects, at the exact height you are building at. No ring means that height is out of reach.
- **A faint sphere.** The full reach of the station.
- **A color.** Green if the piece would connect to that station where it is now. Orange if it is too far.

Other stations of that type within 30 m only get a thin, faint ring, so a base full of workbenches stays readable. The nearest station is the one the game connects the improvement to.

The game measures the distance between the station and the improvement in a straight line in 3D. One floor down, the reach to the sides is shorter than at the station's own level, and the ring shows exactly how much is left.

The lines draw through walls and floors by default, so you can see them from below.

The mod only shows something while an improvement is selected in the build menu. It does not mark improvements that are already built.

## Install

### With a mod manager

In r2modman or Thunderstore Mod Manager, open Settings, choose **Import local mod**, and select the `ExtensionRange-x.y.z.zip` file from the [releases page](../../releases).

### By hand

1. Install [BepInExPack Valheim](https://thunderstore.io/c/valheim/p/denikson/BepInExPack_Valheim/).
2. Copy `ExtensionRange.dll` to `BepInEx/plugins/` in your Valheim folder.
3. Start the game.

On Linux and Steam Deck, the native game needs the launch option `./start_game_bepinex.sh %command%` in Steam. The script comes with BepInExPack.

To check that it loaded, open `BepInEx/LogOutput.log` after starting the game. It should contain a line with `Loading [ExtensionRange`.

### Servers, consoles and crossplay

Do not install it on a dedicated server. It does nothing there. Each player who wants the lines installs it on their own game. Players without it, console players included, can share the same server.

## Configuration

The file is `BepInEx/config/com.csimon.extensionrange.cfg`. The game creates it on first start.

| Key | Default | What it does |
| --- | --- | --- |
| `Enabled` | `true` | Turns the lines on or off. |
| `ShowSphere` | `true` | Draws the full sphere, not only the ring at the build height. |
| `SeeThroughWalls` | `true` | Draws the lines on top of walls and floors. |
| `SearchDistance` | `30` | How far from the piece to look for stations, in meters. |
| `OtherStationsOpacity` | `0.2` | How visible the stations that are not the nearest one are. `0` hides them. |
| `InRange` | green | Color when the piece would connect. |
| `OutOfRange` | orange | Color when the piece is too far. |

## Compatibility

The mod patches nothing. It reads the selected piece and the list of stations every frame and draws its own lines. Mods that change the reach of improvements are followed automatically, because the reach is read from each piece.

## Build from source

You need the .NET SDK 8 or later and a Valheim install that has BepInEx.

```bash
dotnet build -c Release -p:GamePath=/path/to/steamapps/common/Valheim
```

The result is `build/ExtensionRange.dll`. Instead of passing `GamePath` every time, copy `Environment.props.example` to `Environment.props` and edit the path, or set the `VALHEIM_INSTALL` environment variable.

To build the release zip:

```bash
scripts/package.sh
```

## License

MIT. See [LICENSE](LICENSE).
