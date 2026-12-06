# Animal Sounds - Abstract Class Example (C# Windows Forms)

A C# Windows Forms application that demonstrates **abstract classes** and **polymorphism**. The app lets the user register different animals (Dog, Duck) and make them produce sounds. Every animal added to the system is guaranteed to have a `SesCikar()` (MakeSound) method.

## Project Structure

```
HayvanSes
 ├── HayvanSes.Lib      (Class Library)
 │    ├── Hayvan.cs     -> abstract base class
 │    ├── Kopek.cs      -> Dog, inherits from Hayvan
 │    └── Ordek.cs      -> Duck, inherits from Hayvan
 ├── HayvanSes.UI       (Windows Forms App)
 │    ├── Form1.cs
 │    └── Form1.Designer.cs
 └── HayvanSes.UI.slnx  (Solution file)
```

## How It Works

- `Hayvan` is an **abstract class**. It cannot be instantiated directly.
- It declares an **abstract method** `SesCikar()`, so every derived class must implement it.
- `Kopek` (Dog) and `Ordek` (Duck) override `SesCikar()` with their own sound.
- The form stores animals in a list as `Hayvan` objects and calls `SesCikar()` without knowing the concrete type. This is **polymorphism**.
- The UI is connected to the class library through a project reference (`HayvanSes.Lib`).

## Features

- Select an animal type (Dog or Duck) and enter a name
- Add the animal to the list
- Make the selected animal produce its sound
- Make all animals produce their sounds one after another

## Screenshots

![Screenshot 1](ekran1.png)
![Screenshot 2](ekran2.png)

## Requirements

- Windows
- Visual Studio 2022 (version 17.14 or later, required to open the `.slnx` solution file)
- .NET Desktop Development workload

## How to Run

1. Clone or download this repository.
2. Open `HayvanSes.UI.slnx` in Visual Studio.
3. Make sure `HayvanSes.UI` is set as the startup project.
4. Press **F5** to build and run.

## Concepts Used

- Abstract classes and abstract methods
- Inheritance
- Method overriding
- Polymorphism
- Class Library and project references
- Windows Forms
