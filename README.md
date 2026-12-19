# ExtensionRange

Client-only Valheim plugin (BepInEx). While you hold the hammer with a station improvement selected (forge, workbench, cauldron, and so on), it draws how far each matching station reaches:

- A thick ring: where the improvement connects at the height you are building at.
- A faint sphere: the full reach of the station, which the game measures in a straight line in 3D.

Green means the piece would connect to that station, orange means it is too far. The lines draw through walls and floors by default, so they are visible from a basement.

It only draws local lines and sends nothing over the network. The server and other players do not need it.

## Build

```bash
dotnet build -c Release
```

Set the game path first: copy `Environment.props.example` to `Environment.props`, or pass `-p:GamePath=...`. Copy `build/ExtensionRange.dll` to `BepInEx/plugins/`.

Settings are in `BepInEx/config/com.csimon.extensionrange.cfg`.
