# Serpientes y Escaleras (C# / .NET 9)

Juego de mesa Serpientes y Escaleras implementado en C# con diseno orientado a objetos. La logica del juego esta separada del frontend de consola, lo que la hace agnostica a la plataforma y reutilizable.

## Requisitos

- [.NET 9.0 SDK](https://dotnet.microsoft.com/download) o superior.

## Estructura del proyecto

La solucion consta de tres proyectos principales:

| Proyecto | Descripcion |
|---|---|
| `SerpientesYEscaleras.Core` | Biblioteca de clases con toda la logica y reglas del juego (platform-agnostic). |
| `SerpientesYEscaleras.ConsoleApp` | Aplicacion de consola que sirve como interfaz de usuario. |
| `SerpientesYEscaleras.Tests` | Pruebas unitarias (xUnit) que cubren los UATs de las User Stories. |

## Instrucciones para compilar

Desde la raiz del proyecto (donde se encuentra el archivo `.sln`):

```bash
dotnet build
```

## Instrucciones para ejecutar el juego

```bash
dotnet run --project SerpientesYEscaleras.ConsoleApp
```

## Instrucciones para ejecutar las pruebas automatizadas

Desde la raiz del proyecto:

```bash
dotnet test
```

Esto ejecutara todas las pruebas unitarias que validan los UATs (User Acceptance Tests) de las tres User Stories.
