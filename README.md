# Evaluación Sumativa 3 — Juego 3D (Unity 6000.2.3f1 / URP)

Proyecto que extiende el juego de la guía de clases con interacción avanzada, UI, obstáculos,
escenarios conectados y temporizador.

## Cómo abrir y jugar

1. Abrí el proyecto en Unity **6000.2.3f1** (Unity 6.2).
2. Abrí `Assets/Scenes/Escenario1.unity`.
3. Play. Controles: `WASD` / flechas (Input Manager clásico, `Active Input Handling = Both`).

Si Unity pregunta por **TMP Essential Resources**, aceptá (`Window > TextMeshPro > Import TMP Essential Resources`).
Sin eso, los textos de UI no se ven.

## Requerimientos de la pauta → dónde está implementado

| Pts | Requerimiento | Implementación |
| --- | --- | --- |
| 20 | **A** Obstáculos y barreras | `Escenario1/Obstaculos`: 3 pilares (MeshCollider convexo) + 2 barreras con `BoxCollider`. Material `Obstaculo`. |
| 15 | **B** Moneda mejorada | `Assets/Prefabs/Moneda.prefab`: cilindro delgado, material `Oro`, script `Spinner`, tag `Coleccionable`, `BoxCollider.isTrigger`, `Rigidbody` cinemático. |
| 20 | **C** UI contador | `HUD/Panel Monedas` + `TextMeshPro` (`HudController`) con contador en tiempo real. |
| 15 | **D** Victoria | `GameState.AddCoin()` detecta 10/10 y `HudController.ShowVictory()` muestra `¡Ganaste! Monedas recolectadas: X`. |
| 20 | **E** Dos escenarios conectados | `Escenario1` + `Escenario2` unidos por `Portal` (trigger). `LevelController` mantiene el paso bloqueado (`Acceso bloqueado`) hasta recolectar las 5 monedas del escenario 1. Cámara y control se conservan porque `GameManager` persiste entre escenas. |
| 10 | **F** Temporizador | `GameManager.ElapsedTime` + `HudController` (`Tiempo: mm:ss`). Se detiene al ganar porque `Update` no incrementa con `IsGameOver`. |

Nota de diseño: la pauta pide victoria "al recoger todos los objetos" y, a la vez, bloquear el acceso
al escenario 2 "hasta completar el anterior". Para que ambas condiciones sean verificables, hay
**5 monedas en cada escenario**: terminar las 5 del primero abre el portal; completar las 10 gana.

## Regenerar los escenarios (reproducible)

Los escenarios se construyen por código, no a mano:

- Menú: `Juego 3D > Reconstruir escenarios`.
- Línea de comandos:

```powershell
& "C:\Program Files\Unity\Hub\Editor\6000.2.3f1\Editor\Unity.exe" -batchmode -quit `
  -projectPath "D:\Videojuego propio\My project (1)" `
  -executeMethod Juego3D.EditorTools.SceneBuilder.BuildAll `
  -logFile -
```

## Tests

```powershell
& "C:\Program Files\Unity\Hub\Editor\6000.2.3f1\Editor\Unity.exe" -batchmode -quit `
  -projectPath "D:\Videojuego propio\My project (1)" `
  -runTests -testPlatform EditMode -testResults "TestResults.xml" `
  -logFile -
```

Cubren la lógica de puntaje/victoria (`GameState`), el desbloqueo del portal (`LevelProgress`)
y el formato del temporizador (`HudController.FormatTime`).
