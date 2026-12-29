# Simulador de combates Pokémon por turnos

Aplicación de consola en C# y .NET 10 desarrollada como proyecto académico en el ITLA. El jugador elige uno de seis Pokémon para enfrentarse a Rattata y decide en cada turno si quiere atacar, usar un objeto o rendirse.

## Compilación y ejecución

Instala el [SDK de .NET 10](https://dotnet.microsoft.com/es-es/download/dotnet/10.0) y ejecuta estos comandos en una terminal con Git disponible.

```bash
git clone https://github.com/MoisesRAlvarez/Examen-Final-Proyecto-Pkmon-.git
cd Examen-Final-Proyecto-Pkmon-
dotnet build
dotnet run --no-build
```

## Cómo jugar

Escribe el número de una opción y pulsa **Enter**.

| Menú principal | Acción |
| --- | --- |
| 1. Nuevo Combate | Selecciona un Pokémon del equipo para iniciar el combate. |
| 2. Ver Equipo | Consulta los puntos de salud (HP), la energía y los movimientos de cada Pokémon. |
| 3. Inventario | Revisa los objetos disponibles y sus efectos. Puedes usarlos durante el combate. |
| 4. Historial de comandos | Muestra hasta diez comandos recientes de la sesión. |
| 0. Salir | Cierra la aplicación. |

Para probar un combate, elige **1 → 1 → 1 → 1** en los menús sucesivos. Pikachu usará Impactrueno contra Rattata. El registro mostrará el daño y los efectos del movimiento.

### Reglas del combate

- Al atacar, la velocidad determina quién actúa primero. En caso de empate empieza el jugador. Si un Pokémon alcanza al menos el doble de velocidad que su rival, puede actuar dos veces antes de la respuesta.
- Los movimientos consumen energía. Al finalizar cada turno, ambos participantes recuperan hasta 8 puntos de energía.
- Las pociones recuperan HP, el éter restaura energía y el antídoto elimina el estado alterado.
- El combate termina cuando uno de los participantes se queda sin HP. **Rendirse deja al Pokémon elegido con 0 HP**. El equipo conserva sus cambios entre combates de la misma sesión.

## Organización del código

| Ruta | Responsabilidad |
| --- | --- |
| `Program.cs` | Crea el entrenador y arranca el menú. |
| `Models/` | Define el equipo, los Pokémon, los movimientos, los objetos y los datos iniciales. |
| `Combat/` | `MotorCombate` resuelve ataques, objetos y fin de turno. `GestorCombate` registra eventos y procesa efectos temporales. |
| `UI/` | `Menu` gestiona la entrada y salida de consola. `HistorialAcciones` conserva los comandos de la sesión. |

La navegación utiliza una pila (`Stack<string>`) para volver al menú anterior. El registro del combate y los efectos temporales usan colas (`Queue<T>`). El equipo y el inventario se almacenan en listas (`List<T>`).