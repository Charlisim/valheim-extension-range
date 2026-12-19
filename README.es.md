# Valheim Extension Range

[English](README.md)

Un mod de BepInEx para Valheim que muestra hasta dónde llega una estación de trabajo mientras colocas una de sus mejoras. Está pensado para las mejoras que van en otra planta, como un sótano debajo de la forja, donde no se sabe si la pieza seguirá contando.

El mod es solo de cliente. Dibuja líneas en tu pantalla y no envía nada por la red. El servidor no lo necesita y quien no lo tenga no nota nada.

Compilado contra Valheim 1.0.32 y BepInExPack Valheim 5.4.23. Todavía no se ha probado en partida. Si algo falla, [abre una incidencia](../../issues).

## Qué muestra

Con el martillo en la mano, selecciona una mejora de cualquier estación: banco de trabajo, forja, caldero, mesa de artesano, forja negra, mesa de galdr, etc. La estación más cercana de ese tipo recibe:

- **Un anillo grueso.** La zona donde la mejora conecta, a la altura exacta a la que estás construyendo. Si no hay anillo, esa altura queda fuera de alcance.
- **Una esfera tenue.** El alcance completo de la estación.
- **Un color.** Verde si la pieza conectaría con esa estación donde está ahora. Naranja si queda demasiado lejos.

Las demás estaciones de ese tipo a menos de 30 m solo reciben un anillo fino y tenue, para que una base llena de bancos de trabajo siga siendo legible. La más cercana es la estación a la que el juego conecta la mejora.

El juego mide la distancia entre la estación y la mejora en línea recta y en 3D. Una planta más abajo, el alcance hacia los lados es menor que al nivel de la estación, y el anillo muestra exactamente cuánto queda.

Por defecto las líneas se ven a través de paredes y suelos, así que se ven desde abajo.

El mod solo muestra algo mientras hay una mejora seleccionada en el menú de construcción. No marca las mejoras ya construidas.

## Instalación

### Con un gestor de mods

En r2modman o Thunderstore Mod Manager, abre Settings, elige **Import local mod** y selecciona el archivo `ExtensionRange-x.y.z.zip` de la [página de versiones](../../releases).

### A mano

1. Instala [BepInExPack Valheim](https://thunderstore.io/c/valheim/p/denikson/BepInExPack_Valheim/).
2. Copia `ExtensionRange.dll` a `BepInEx/plugins/` en la carpeta de Valheim.
3. Arranca el juego.

En Linux y Steam Deck, el juego nativo necesita la opción de lanzamiento `./start_game_bepinex.sh %command%` en Steam. El script viene con BepInExPack.

Para comprobar que se cargó, abre `BepInEx/LogOutput.log` después de arrancar el juego. Debe contener una línea con `Loading [ExtensionRange`.

### Servidores, consolas y crossplay

No lo instales en un servidor dedicado. Ahí no hace nada. Cada jugador que quiera ver las líneas lo instala en su propio juego. Quien no lo tenga, jugadores de consola incluidos, puede compartir el mismo servidor.

## Configuración

El archivo es `BepInEx/config/com.csimon.extensionrange.cfg`. El juego lo crea en el primer arranque.

| Clave | Por defecto | Qué hace |
| --- | --- | --- |
| `Enabled` | `true` | Activa o desactiva las líneas. |
| `ShowSphere` | `true` | Dibuja la esfera completa, no solo el anillo a la altura de construcción. |
| `SeeThroughWalls` | `true` | Dibuja las líneas por encima de paredes y suelos. |
| `SearchDistance` | `30` | Distancia en metros a la que busca estaciones desde la pieza. |
| `OtherStationsOpacity` | `0.2` | Cuánto se ven las estaciones que no son la más cercana. `0` las oculta. |
| `InRange` | verde | Color cuando la pieza conectaría. |
| `OutOfRange` | naranja | Color cuando la pieza queda lejos. |

## Compatibilidad

El mod no parchea nada. Lee cada fotograma la pieza seleccionada y la lista de estaciones, y dibuja sus propias líneas. Los mods que cambian el alcance de las mejoras se respetan solos, porque el alcance se lee de cada pieza.

## Compilar desde el código

Necesitas el SDK de .NET 8 o posterior y un Valheim con BepInEx instalado.

```bash
dotnet build -c Release -p:GamePath=/ruta/a/steamapps/common/Valheim
```

El resultado es `build/ExtensionRange.dll`. Para no pasar `GamePath` cada vez, copia `Environment.props.example` a `Environment.props` y edita la ruta, o define la variable de entorno `VALHEIM_INSTALL`.

Para generar el zip de la versión:

```bash
scripts/package.sh
```

## Licencia

MIT. Consulta [LICENSE](LICENSE).
