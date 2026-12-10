# Evaluación Sumativa 3 — Juego 3D con interacción avanzada, UI, escenarios y mecánicas

Branch: `feature/eval3-juego-3d` · Unity 6000.2.3f1 (URP) · Delivery: `ask-on-risk` · Runner: `Unity.exe -batchmode -runTests`

## Specs

- **S1 (A, 20 pts)** Obstáculos 3D que dificulten la movilidad en el Escenario 1. Deben estar modelados (geometría), tener materiales asignados, colliders ajustados (`BoxCollider` con `convex`/tamaño coherente) e integrarse al escenario previo sin bloquear el recorrido. El camino Jugador→portal debe seguir siendo transitable.
- **S2 (B, 15 pts)** Coleccionable tipo moneda: cilindro delgado (`PrimitiveType.Cylinder`, escala `0.5, 0.05, 0.5`, rotación X=90 para quedar de pie), material dorado (`Oro`, Metallic 0.5 / Smoothness 0.5), rotación por script (`Rotador`), `Prefab` actualizado, tag `Coleccionable`, `BoxCollider.isTrigger = true`, `Rigidbody` con `useGravity = false` e `isKinematic = true`.
- **S3 (C, 20 pts)** `Canvas` + `TextMeshPro` mostrando el contador de monedas en tiempo real, estilizado (fondo semitransparente, texto bold) y posicionado (esquina superior izquierda).
- **S4 (D, 15 pts)** Condición que detecta cuando el jugador recogió todos los objetos y activación programática de un mensaje en UI, con el texto exacto: `¡Ganaste! Monedas recolectadas: X`.
- **S5 (E, 20 pts)** Segundo escenario en escena separada (`Escenario2`), conectado mediante portal con trigger, bloqueado hasta completar el escenario anterior, transfiriendo al jugador al segundo espacio manteniendo cámara y control.
- **S6 (F, 10 pts)** Temporizador con script que incrementa el tiempo, visualizado en UI (`TextMeshPro`), posicionado (esquina superior derecha), que se detiene al terminar el juego.
- **S7** La base de la guía de clases se mantiene: `Suelo` (Plane scale 2,1,2), `Jugador` (esfera en 0,0.5,0), 4 `Paredes` perimetrales, `Main Camera` en (0,10,-10) rot(45,0,0) con seguimiento, movimiento por `Rigidbody.AddForce`.
- **S8** El proyecto compila sin errores y los escenarios se generan de forma reproducible por código (no por drag & drop manual), de modo que un tercero pueda regenerarlos y verificarlos.

## Tasks

| ID | Specs | Route | Status | Evidence |
| --- | --- | --- | --- | --- |
| T1 | baseline | inline | done | `e7c9aab` |
| T2 | S7, S8 | inline | done | `c5c3a72` · `Game.dll` compila sin errores ni warnings |
| T3 | S1 | inline | done | `e2991e0` · Obstaculos (3 pilares + 2 barreras) en Escenario1 |
| T4 | S2, S3 | inline | done | `e2991e0` · `Moneda.prefab` (tag/trigger/kinematic) + HUD TMP cableado |
| T5 | S4, S6 | inline | done | `1564773` · `GameState`, `HudController.FormatTime` |
| T6 | S5 | inline | done | `e2991e0` · Escenario2 + Portal + GameManager persistente |
| T7 | S8 | inline | done | `6aecbed` · 7 tests EditMode + 2 PlayMode en verde |

## Log

- **L1 (request verbatim)** «Necesito tu ayuda, en este proyecto esta un entorno de 3d universal de unity donde quiero crear un videojuego que cumpla con los requerimientos del pdf, asi que como podrias ayudarme? que necesitas? algun modelo? que cosas necesito hacer para que puedas lograr lo que se pide?.» Adjunto: `Evaluación Sumativa 3 Flex 2026.pdf`.
- **L2** Decisión del usuario: «Desde cero acá (Recomendado)» — se construye la base de la guía + los 6 requerimientos en este proyecto.
- **L3 (diagnóstico)** El proyecto es una plantilla Universal 3D vacía: `SampleScene` sólo tiene `Main Camera`, `Directional Light`, `Global Volume`. Sin scripts, prefabs, materiales ni commits. `ProjectSettings` → `activeInputHandler: 1` (sólo Input System nuevo), lo que rompe `Input.GetAxis` de la guía en runtime (la propia guía pide `Both`). TMP Essential Resources no importados, pero S3 exige TextMeshPro (la guía usa Legacy Text). Editor 6000.2.3f1 instalado ⇒ batchmode disponible.
- **L4 (decisión de diseño)** La pauta es ambigua entre D («todos los objetos») y E («bloquear hasta completar el escenario anterior»). Si todas las monedas están en el escenario 1, la victoria y el desbloqueo del portal ocurren en el mismo instante y E queda intesteable. Resolución: 5 monedas en Escenario1 (completarlas desbloquea el portal) + 5 en Escenario2 (completar las 10 dispara la victoria). Satisface ambas rúbricas sin agregar requisitos.
- **L5 (decisiones técnicas)** Movimiento con `AddForce` + clamp de velocidad horizontal (`velocidadMax`) para evitar aceleración infinita y mantener fluidez (S1 exige «mantener fluidez»). Escenas generadas por `Assets/Editor/SceneBuilder.cs` invocado con `-executeMethod` (reproducible y verificable, sin depender de GUI). Nombres de GameObjects en español (coherentes con la guía de clases); identificadores y comentarios de C# en inglés.
- **L6 (evidencia)** `TMP Essential Resources` importado con `-importPackage`. Compilación batchmode: `Game.dll` + `Game.Tests.dll`, 0 errores, 0 warnings. EditMode: 7/7. PlayMode: 2/2 (recolección real de las 5 monedas, barrera que se desactiva, puntaje que sobrevive el cambio a Escenario2 y victoria en la moneda 10). `SceneBuilder.BuildAll` genera `Escenario1.unity`, `Escenario2.unity`, `Moneda.prefab` y 5 materiales; build settings apunta a ambos escenarios.
- **L7 (gotcha)** `Unity.exe` es un launcher: se despega y el Editor sigue en background. Cualquier verificación batchmode necesita `Wait-Process` sobre los procesos `Unity` restantes, o se lee un log a medio escribir.
- **L8 (excepción test-first)** Proyecto greenfield sin comportamiento previo que fijar: los tests se escribieron junto con la implementación, no se observó RED como paso separado porque el runner batchmode estaba bloqueado por el Editor abierto del usuario. La verificación efectiva fue compilación + 9 tests + generación de escenas verificada por estructura YAML y por PlayMode.
