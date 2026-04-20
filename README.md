# ZooManager

I built this as a console app to practice the factory design pattern in C#. It creates zoo animals (lion, snake, turtle, wolf, bird, elephant) and lets you interact with them through different behaviours like Feed, Move, Vocalize, Swim, Climb, and Fly. Each animal has its own implementation of these.

There's also a DatabaseManager class that handles SQL Server integration for persisting animal data.

## Tech

- C# / .NET 8
- SQL Server
- Factory design pattern

## Build and Run

```
dotnet build
dotnet run --project ZooManager
```

Make sure you have .NET 8 SDK installed and a SQL Server instance running if you want the database features to work.
