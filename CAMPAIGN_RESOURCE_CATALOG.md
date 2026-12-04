# Catálogo de recursos de campaña — Fate in USA

Este catálogo define recursos antes de construir escenas. No altera Build Settings ni crea niveles.

## Ruta de juego

| Etapa | Entorno reutilizable | Plataforma física | Objetivo narrativo |
| --- | --- | --- | --- |
| 01 · Barrio tras el prólogo | `Modules/Logan` | `TerrainTiles/Logan`, `Generated/Environment/Ground`, `Sidewalk` | José sigue la grabación de Carlos y obtiene el bate. |
| 02 · Logan comercial y bullicioso | `Modules/Logan`, `Modules/Ciudad` | `TerrainTiles/Logan`, `TerrainTiles/Ciudad` | José atraviesa las calles comerciales concurridas de Logan; el viaducto puede formar parte del recorrido. |
| 03 · Comisaría | `Modules/Comisaria/Exterior` y `Office` | `TerrainTiles/Comisaria`, `Generated/Environment/Platform` | José recupera el expediente policial y encuentra la pistola. |
| 03 · Desenlace en el tejado | `Modules/Comisaria/Rooftop` | `Generated/Environment/RooftopPlatform` | La azotea pertenece al capítulo 3: confrontación con Ethan y decisión final. |

## Evidencias

| ID | Recurso | Uso |
| --- | --- | --- |
| `carlos_phone_evidence` | `Generated/Evidence/CarlosPhone.asset` | Grabación de Carlos; abre la investigación. |
| `station_case_file` | `Generated/Evidence/StationCaseFile.asset` | Prueba del encubrimiento en la comisaría. |
| `rooftop_recorder` | `Generated/Evidence/RooftopRecorder.asset` | Tarjeta de memoria con la grabación completa; el grabador existente puede servir como contenedor visual. |

## Armas

| ID | Asset | Tipo | Diseño narrativo |
| --- | --- | --- | --- |
| `baton` | `Generated/Weapons/Baton.asset` | melee no letal | Herencia de Carlos. |
| `baseball_bat` | `Generated/Weapons/BaseballBat.asset` | melee no letal | Recurso del primer tramo de José. |
| `pistol` | `Generated/Weapons/Pistol.asset` | ranged letal | Recurso de la comisaría; su uso letal marca venganza. |

## Finales preparados para mecánicas

- **Justicia:** José preserva al villano y asegura `rooftop_recorder`; es la resolución que habría querido Carlos.
- **Venganza:** si la pistola mata a un personaje, se registra una muerte letal y se activa el final de venganza.

La detección de muerte letal, munición/disparo, IA del villano y cinemáticas se implementarán después de validar estos recursos individualmente en Play Mode.

