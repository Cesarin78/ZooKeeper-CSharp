# ZooKeeper – C# OOP Zoo Simulation

This program is a console-based zoo simulation built in C# that processes real-time events like animal births, deaths, fights, feedings, and plagues. Developed as part of COSC 2347 – Special Topics class at Sam Houston State University.

---

## Features

- Simulates a zoo that tracks animals across multiple days
- Processes events from an input file line by line
- Supports 4 animal types: Monkey, Lion, Alligator, and Predator
- Generates a full zoo report showing each animal's birth day, death day, and stats

---

## Concepts Used

- **Inheritance** – All animal types extend a shared abstract `Animal` base class
- **Interfaces** – `IFeedable` enforces a `Feed()` method on every animal
- **Enums** – `AnimalClassification` categorizes animals as Mammal, Reptile, or Extraterrestrial
- **Polymorphism** – `Predator` overrides `Feed()` to eat all other live animals
- **Exception Handling** – File reading and enum parsing are wrapped in try/catch blocks
- **Generics** – `List<Animal>` is used to manage the zoo's animal collection

---

## How It Works

The program reads a plain text input file where each line is a command:

| Command | Description |
|---|---|
| `Birth [Animal]` | Adds a new animal to the zoo |
| `Death [Animal]` | Kills the first live animal of that type |
| `Fight [Animal1] [Animal2]` | The weaker animal dies |
| `Feeding` | Every live animal eats; Predator kills all others |
| `Plague [Classification]` | Kills all live animals of that classification |
| `Sunrise` | Advances the day counter |
| `Report` | Prints the full zoo roster |

---

## Tech Stack

- **Language:** C#
- **Framework:** .NET Framework 4.7.2
- **IDE:** Visual Studio 2022
