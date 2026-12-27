# Turno Nocturno

Juego de consola en C# para el curso **Arquitectura de Videojuegos** de la Corporación Unificada Nacional de Educación Superior (CUN).

Este repositorio corresponde al **primer corte** de la refactorización del juego original. El código original estaba mal arquitecturado a propósito: todo vivía en un solo archivo `Program.cs`, con estado global, listas paralelas y el bucle principal mezclando entrada, lógica y dibujo. En este ACA se diagnostica ese código y se ejecuta el primer paso del rescate.

## Integrantes

- Camilo Andres Melo Huertas
- Brayan Steven Castelblanco Utria

**Docente:** Oswaldo Andres Ordoñez Bolaños  
**Asignatura:** Arquitectura de Videojuegos  
**Periodo:** Bloque 26ES6 · Corte II · Diciembre de 2026

## Cómo ejecutar el juego

Requisitos: tener instalado el SDK de .NET 8 (o superior con `RollForward` habilitado).

```bash
dotnet run