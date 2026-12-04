# Base de recursos — Fate in USA

Esta base se prepara antes de armar escenas. La auditoría se realizó sin abrir Unity ni modificar escenas.

## Recursos existentes validados

| Recurso | Ubicación | Estado |
| --- | --- | --- |
| Carlos | `Art/Prepared/Characters/Carlos/` | 16 PNG: `frame_r01_c01` a `frame_r04_c04`; importación Sprite, Point, sin mipmaps ni compresión. |
| José | `Art/Prepared/Characters/JOSE/` | 16 PNG con la misma nomenclatura. La carpeta fuente conserva `JOSE`; los recursos generados usan `Jose`. |
| Enemigo | `Art/Prepared/Characters/Enemigo/` | 16 PNG con la misma nomenclatura. |
| Suelo Logan | `Art/Prepared/Modules/Logan/Streets/` | Módulos visibles de acera y carretera disponibles; el manifiesto los marca como `ground`. |
| Entornos | `Art/Prepared/Modules/{Logan,Ciudad,Comisaria}/` | Fachadas, props, vehículos, estructuras y decoración disponibles. No son suelo automáticamente. |
| TerrainTiles | `Art/Prepared/TerrainTiles/` | Texturas repetibles disponibles. Los tiles de carretera, banqueta, concreto y piso se preparan con collider Grid; grietas y decoración conservan collider None. |

## Convención de personajes

Cada personaje usa una cuadrícula 4×4 ya separada: fila 1 `Idle`, fila 2 `Walk`, fila 3 `Jump` y fila 4 `Fall`; las columnas 1–4 son los frames en orden. Todos los frames de personajes deben usar pivote inferior central, PPU 128, filtro Point, mipmaps desactivados y compresión desactivada. `FatePreparedArtImporter` corrige esos ajustes al ejecutarse en Unity.

## Recursos generados no destructivos

Menú: **Fate in USA → Resources → Build character animations and prefabs**. No crea ni modifica escenas.

| Personaje | Clips y controlador | Prefab |
| --- | --- | --- |
| Carlos | `Generated/Characters/Carlos/{Carlos_Idle,Walk,Jump,Fall}.anim`, `Carlos_Animator.controller` | `Generated/Characters/Carlos_Player.prefab`: SpriteRenderer, Animator, Rigidbody2D, BoxCollider2D, Health y CharacterMotor2D. |
| José | `Generated/Characters/Jose/{Jose_Idle,Walk,Jump,Fall}.anim`, `Jose_Animator.controller` | `Generated/Characters/Jose_Player.prefab`: misma base jugable que Carlos. |
| Enemigo | `Generated/Characters/Enemigo/{Enemigo_Idle,Walk,Jump,Fall}.anim`, `Enemigo_Animator.controller` | `Generated/Characters/Enemigo_Patrol.prefab`: Rigidbody2D, collider sólido, Health, PatrolEnemy2D y el hijo trigger `DamageTrigger` con DamageOnTouch. |

Los tres controladores usan los parámetros `Speed` (float), `VerticalSpeed` (float) y `Grounded` (bool). El generador valida los 16 sprites de cada personaje antes de crear recursos; si falta uno, falla con la ruta concreta. Nunca borra ni sustituye un asset existente, incluso dentro de `Generated`. Las rutas existentes `Animations/Carlos`, `Animations/Jose` y `Prefabs/Characters` no se modifican.

`GroundResourceBuilder` crea, sin escenas, los prefabs físicos en `Generated/Environment/{Ground,Sidewalk,Platform}/`: carretera a partir de `Modules/Logan/Streets/road_module_*`, banqueta desde `sidewalk_module_*` y plataformas desde los TerrainTiles físicos. Cada uno tiene una raíz física con capa `Ground`, `BoxCollider2D` sólido y `GroundModule2D`, y un hijo `Visual` con el `SpriteRenderer`; por tanto, la decoración no comparte el objeto de colisión. Los Tile assets generados se guardan en `Generated/Environment/Tiles/`.

## Scripts y dependencias

- `CharacterMotor2D` requiere Rigidbody2D, Collider2D y Animator; busca las capas `Ground` y opcionalmente `Platforms`.
- `PatrolEnemy2D` actualiza los tres parámetros de Animator y requiere límites izquierdo/derecho asignados en el prefab instanciado o en la escena futura.
- `Health` proporciona vida para personajes y enemigos. `DamageOnTouch` aplica daño inmediato y con intervalo independiente por objetivo.
- `IDamageable2D` desacopla ataques y peligros de una clase de vida concreta. `Health` implementa esa interfaz, expone `Current`, `Maximum`, `IsDead`, curación opcional, invulnerabilidad breve y retroceso horizontal.
- `PlayerAttack2D` usa clic izquierdo para el ataque principal por solapamiento circular, evita repetir objetivo dentro del mismo golpe y reserva clic derecho mediante UnityEvent para una acción secundaria futura. No usa J ni teclas numéricas.
- `PatrolEnemy2D` se detiene al morir, desactiva su `DamageTrigger` y expone `onPatrolDeath` para animación o destrucción futura.
- `GroundModule2D` exige un Collider2D, fuerza `isTrigger = false` y requiere que exista la capa de proyecto **Ground**. No debe aplicarse a fondos panorámicos.

## Mecánicas reutilizables preparadas

Los siguientes scripts no contienen referencias a escenas ni UI:

- `PlayerActor2D`: marcador genérico de jugador. Los controladores `CharacterMotor2D`, `JosePlatformController` y `PrologueCharacterController` lo requieren para instancias nuevas; su resolvedor central también reconoce instancias heredadas de esos tres controladores sin modificar escenas.
- `Interactable2D`: detecta exclusivamente `PlayerActor2D` o los controladores de jugador compatibles mediante trigger, comprueba distancia y activa la interacción con **E**. Expone `UnityEvent onInteracted` para puertas, pickups, objetivos o cinemáticas futuras.
- `EvidencePickup`: contiene ID, nombre visible y descripción corta; se recoge solo una vez mediante `Interactable2D`, notifica a su `ObjectiveTracker` asignado y se desactiva.
- `ObjectiveTracker`: recibe una lista de IDs requeridos, expone `CurrentProgress`, `MaximumProgress` e `IsComplete`, y ejecuta `onAllObjectivesCompleted` al registrar todos los IDs configurados.
- `Checkpoint2D` y `ZoneExitTrigger2D`: triggers exclusivos de jugador con UnityEvent, listos para conectar después a guardado, final de zona, transición o cinemática.
- `CheckpointRegistry`: conserva en memoria el último `Checkpoint2D` activado y expone su posición de respawn, incluso cuando todavía no hay checkpoint activo.
- `PlayerRespawn2D`: escucha la muerte de `Health`, muestra opcionalmente el mensaje narrativo “Has caído. Volviendo al último punto seguro…”, espera una duración configurable, restaura vida, reinicia Rigidbody2D y devuelve al jugador al checkpoint o a su posición inicial. No recarga escenas.

El generador **Fate in USA → Resources → Build gameplay prefabs** crea sin sustituir assets existentes:

| Prefab generado | Ruta | Componentes |
| --- | --- | --- |
| Evidencia genérica | `Generated/Gameplay/Evidence_Interactable.prefab` | CircleCollider2D trigger, Interactable2D, EvidencePickup |
| Punto de control | `Generated/Gameplay/Checkpoint.prefab` | BoxCollider2D trigger, Checkpoint2D |
| Final de zona | `Generated/Gameplay/ZoneExitTrigger.prefab` | BoxCollider2D trigger, ZoneExitTrigger2D |

**Conexión futura:** en el prólogo de Carlos, crear un `ObjectiveTracker` con el ID del teléfono/evidencia y asignarlo al `EvidencePickup`; enlazar su evento de completado al siguiente paso narrativo. Para José se reutiliza el mismo tracker con su lista de pruebas y el `ZoneExitTrigger2D` puede reaccionar al objetivo completo mediante UnityEvent. No se crea UI, escena ni referencia de nivel en esta fase.

El respawn no reinicia `ObjectiveTracker`: sus IDs recogidos permanecen en memoria. Tampoco reactiva `EvidencePickup`, que queda desactivado tras recogerse. No hay guardado en disco; al cambiar o reiniciar la ejecución estos datos vuelven a su estado inicial.

## Secuencia narrativa y transferencia de protagonista

`GameSessionState` conserva solo en memoria el protagonista activo (`Carlos` o `Jose`) y las flags `CarlosPrologueCompleted` y `CarlosEvidenceSecured`; no carga escenas ni escribe datos en disco.

El flujo reutilizable del prólogo será: **Carlos explora → recoge evidencia → llega a `PrologueResolution2D` → se bloquea su control → `NarrativeSequence2D` reproduce mensajes configurables → se marca evidencia/prólogo completados → protagonista activo pasa a José → `onHandoffToJose` queda disponible para conectar más adelante la carga visual de la siguiente escena y la cinemática final**.

`NarrativeSequence2D` admite mensajes con duración individual, eventos de inicio/final y `NarrativeMessageSystem` opcional. Puede restaurar el control al terminar según su configuración. Es compatible con `CharacterMotor2D`, `JosePlatformController` y `PrologueCharacterController` mediante `PlayerActor2D`.

El generador crea `Generated/Gameplay/PrologueResolutionTrigger.prefab` con trigger, `NarrativeSequence2D` y `PrologueResolution2D`, pero sin mensajes definitivos ni tracker asignado. En Unity se debe asignar el `ObjectiveTracker` del prólogo y, opcionalmente, GameSessionState/NarrativeMessageSystem antes de validar el prefab.

## Armas y equipamiento

`WeaponDefinition2D` contiene ID, nombre, descripción, sprite, daño, alcance, enfriamiento y tipo de ataque. `WeaponInventory2D` conserva el arma equipada en memoria y notifica cambios; `PlayerAttack2D` toma daño, alcance y enfriamiento de esa arma y solo usa sus valores base seguros cuando no hay equipamiento.

`WeaponPickup2D` usa `Interactable2D`, entrega una definición al inventario del jugador una sola vez y puede disparar un UnityEvent narrativo. `WeaponVisualPresenter2D` muestra el sprite del arma equipada como hijo del personaje y lo invierte con su orientación.

El generador **Build weapon resources** crea sin modificar arte original:

- `Generated/Weapons/Baton.asset`, usando `Art/Prepared/Weapons/baton.png`.
- `Generated/Weapons/WeaponPickup.prefab`, pickup genérico configurable.
- `Generated/Weapons/BatonPickup.prefab`, pickup configurado con la definición de batuta.

Flujo previsto: Carlos obtiene o porta la evidencia; el final del prólogo marca la transferencia de la batuta en `GameSessionState`; en la siguiente etapa José recibe o equipa `Baton.asset`. No se implementan armas de fuego ni munición en esta fase.

## Presentación reutilizable

Los presentadores no buscan componentes por frame: se suscriben a eventos de `Health`, `ObjectiveTracker` e `Interactable2D`.

- `HealthHudPresenter`: enlaza un `Health` y un `TMP_Text`; muestra vida actual/máxima.
- `ObjectiveHudPresenter`: enlaza un `ObjectiveTracker` y muestra, por defecto, `Evidencia: actual/máximo`.
- `InteractionPromptPresenter`: enlaza un `Interactable2D`; muestra `E — Interactuar` únicamente cuando ese objeto está realmente disponible para el jugador.
- `NarrativeMessageSystem`: mantiene una cola de mensajes cortos con duración configurable y expone `ShowMessage(string)` para UnityEvent.

El generador **Fate in USA → Resources → Build presentation prefabs** crea de forma no destructiva en `Generated/UI/`: `HealthHud`, `ObjectiveHud`, `InteractionPrompt` y `NarrativeMessage`. Cada prefab contiene un Canvas aislado y un texto TextMeshPro, pero no se inserta en ninguna escena.

**Conexiones futuras en Unity:** insertar las instancias UI bajo el Canvas elegido; asignar el `Health` del jugador a HealthHud, el tracker activo a ObjectiveHud, el interactuable contextual a InteractionPrompt y enlazar evidencias/tutoriales/cinemáticas a `NarrativeMessageSystem.ShowMessage`. Ejecutar después **Validate presentation prefabs** para comprobar Canvas, presentador y TMP_Text.

## Pendiente antes de construir niveles

### Procedimiento obligatorio al abrir Unity

1. Revisar o crear las capas **Ground**, **Platforms**, **Player** y **Triggers**.
2. Ejecutar **Fate in USA → Resources → Prepare all resources**. El pipeline prepara, en orden, importación de arte, personajes, suelo físico, gameplay, presentación y armas; se detiene e informa la etapa si falla.
3. Ejecutar **Fate in USA → Resources → Validate all generated resources**.
4. Corregir todos los errores informados antes de crear o modificar cualquier escena.

### Checklist: base lista para construir nivel

- [ ] Las cuatro capas requeridas existen.
- [ ] Carlos, José y Enemigo están generados en `Generated/Characters`.
- [ ] Hay prefabs de suelo físico visibles en `Generated/Environment`.
- [ ] Gameplay, UI y batuta generados pasan sus validadores.
- [ ] El reporte de preparación no enumera recursos ni prefabs faltantes.
- [ ] Objetivos, checkpoints, respawn, combate, interacción y transferencia narrativa fueron revisados en Play Mode.

1. Abrir Unity y comprobar que exista la capa `Ground`; es obligatoria antes de generar suelo físico.
2. Ejecutar **Fate in USA → Assets → Prepare Art Import Settings and Tiles**.
3. Ejecutar **Fate in USA → Resources → Build character animations and prefabs**.
4. Ejecutar **Fate in USA → Resources → Build physical ground prefabs**.
5. Ejecutar **Fate in USA → Resources → Build gameplay prefabs**.
6. Ejecutar **Fate in USA → Resources → Build presentation prefabs**.
7. Ejecutar **Validate generated prefabs**, **Validate gameplay prefabs** y **Validate presentation prefabs**; corregir cualquier error informado.
8. Para cada evidencia futura, definir ID único, texto y ObjectiveTracker; configurar los UnityEvent de checkpoint/salida según el flujo narrativo.
9. Insertar los prefabs UI en el Canvas de la escena futura y asignar sus fuentes (`Health`, ObjectiveTracker, Interactable2D) sin duplicar HUDs.
10. Asignar un `CheckpointRegistry` compartido a los checkpoints y `PlayerRespawn2D`; configurar posición inicial y mensaje opcional de respawn.
11. Ejecutar **Build weapon resources** y **Validate weapon resources**; asignar/equipar `Baton.asset` a José cuando se conecte la siguiente etapa.
12. Configurar capas de daño del `PlayerAttack2D` para que incluyan enemigos y excluyan decoración/suelo; verificar radio y retroceso.
13. Comprobar visualmente pivotes, tamaños de BoxCollider2D, orden de render y velocidades; los tamaños actuales son valores iniciales reutilizables.
14. Al instanciar cada enemigo, asignar `leftLimit` y `rightLimit`; no se crean marcadores ni escenas desde este paquete.
15. Validar en Play Mode animación, interacción, colisión, muerte, respawn y equipamiento antes de componer el prólogo o Barrio Logan.

## Controles tentativos

| Control | Acción |
| --- | --- |
| A/D o flechas | Movimiento horizontal |
| Espacio | Salto |
| E | Interactuar |
| Clic izquierdo | Ataque principal |
| Clic derecho | Acción secundaria reservada |

`J` y las teclas numéricas no se usan para atacar.
