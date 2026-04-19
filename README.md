READNE.md

# ⚡ Pokémon Battle Engine - OOP & Data Structures

Un motor de combate por turnos basado en la popular franquicia, desarrollado en C# para consola. Más que un juego, este proyecto es una demostración técnica de arquitectura de software, gestión de memoria y aplicación práctica de estructuras de datos fundamentales.

Desarrollado como parte de mi formación en Inteligencia Artificial en el ITLA, buscando siempre aplicar estándares de la industria en cada línea de código.

## 🎯 Objetivo del Proyecto

El propósito principal de este repositorio es demostrar el dominio de:
- **Programación Orientada a Objetos (POO):** Encapsulamiento, herencia y polimorfismo.
- **Estructuras de Datos:** Implementación estratégica de memoria dinámica.
- **Principios SOLID:** Específicamente el Principio de Responsabilidad Única (SRP) mediante la separación de la lógica de combate, la gestión de la UI y los modelos de datos.
- **Clean Code:** Uso de enumeradores (Enums), delegados (`Action`), consultas LINQ y nombres de variables autodescriptivos sin "Magic Strings".

## 🏗️ Arquitectura y Estructuras de Datos Aplicadas

El núcleo del sistema toma decisiones eficientes de almacenamiento según la necesidad computacional:

* **`Queue<T>` (FIFO):** Utilizado en el `GestorCombate` para procesar el orden de los turnos basado en la velocidad (Priority Queue) y para registrar el historial secuencial del combate (Battle Log).
* **`Stack<T>` (LIFO):** Implementado para la navegación de menús anidados y para el sistema de "Deshacer" (Undo) de comandos, permitiendo revertir el estado del sistema de forma eficiente.
* **`List<T>` con LINQ:** Maneja el equipo del jugador y el inventario. Expuesto de forma segura mediante `IReadOnlyCollection` para evitar mutaciones no deseadas desde clases externas.

## 🛠️ Tecnologías y Herramientas

* **Lenguaje:** C# (.NET)
* **Entorno de Desarrollo:** Visual Studio Code (VS Code)
* **Paradigmas:** OOP, Event-Driven CLI

## 🚀 Cómo ejecutarlo localmente

1. Clona este repositorio:
   ```bash
   git clone [https://github.com/polancox999-glitch/Examen-Final-Proyecto-Pkmon-.git clone https://github.com/polancox999-glitch/Examen-Final-Proyecto-Pkmon-.git