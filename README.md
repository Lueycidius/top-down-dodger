# Top-Down Dodger (Godot 4 & C#)

A 2D top-down arcade project built to practice C# scripting, node-based scene architecture, and game loop logic in Godot 4.

## Current Status & Features
* [x] **Project & Scene Architecture:** Modular setup separating `Main`, `Player`, and `Enemy` scenes.
* [x] **Player Movement:** Responsive 2D directional movement with screen-boundary clamping in `Player.cs`.
* [ ] **Enemy Spawning & Despawning:** *(In Progress)* Timed enemy wave spawning, directional movement, and automatic cleanup off-screen.
* [ ] **Collision & Game Over State:** *(Planned)* Hit detection and score tracking.

## Project Structure
* `scenes/Main.tscn` & `scripts/Main.cs` — Core game loop controller and timer management.
* `scenes/Player.tscn` & `scripts/Player.cs` — Handles user input vectors, movement speed, and screen boundaries.
* `scenes/Enemy.tscn` & `scripts/Enemy.cs` — Controls obstacle velocity and memory cleanup when exiting the viewport.

## Key Concepts Practiced
* **Object-Oriented Scripting:** Writing decoupled C# classes that communicate via Godot signals and node references.
* **Resource & Memory Management:** Despawning off-screen entities (`QueueFree()`) to prevent memory leaks during active gameplay.
* **Version Control:** Configuring `.gitignore` to exclude engine caches (`.godot/`) and .NET build artifacts (`bin/`, `obj/`).

## Tech Stack
* **Engine:** Godot 4.8 (.NET)
* **Language:** C# (.NET 10)
* **Version Control:** Git & GitHub Desktop
