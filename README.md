# C# Game Centeral

A central hub for C# games. This repository serves as a collection of small-to-medium C# game projects, organized as submodules so each game can be developed, versioned, and maintained independently while still being consumable from one central location.

[![.NET](https://img.shields.io/badge/.NET-6%20%7C%207%20%7C%208-blue?logo=dotnet)](https://dotnet.microsoft.com/)
[![C#](https://img.shields.io/badge/C%23-12.x-purple?logo=c-sharp)](https://dotnet.microsoft.com/languages/csharp)
[![License: MIT](https://img.shields.io/badge/License-MIT-green.svg)](LICENSE)

---

## Table of Contents

- [About](#about)
- [Features](#features)
- [Project Structure](#project-structure)
- [Getting Started](#getting-started)
  - [Prerequisites](#prerequisites)
  - [Cloning the Repository](#cloning-the-repository)
  - [Building](#building)
  - [Running](#running)
- [Submodules](#submodules)
- [Adding a New Game](#adding-a-new-game)
- [Contributing](#contributing)
- [License](#license)
- [Contact](#contact)
- [Acknowledgments](#acknowledgments)

---

## About

**C# Game Centeral** is a central repository that aggregates C# game projects. Rather than cramming every game into a single monolithic codebase, each game lives in its own repository and is pulled in as a [Git submodule](https://git-scm.com/book/en/v2/Git-Tools-Submodules). This keeps each game's history, issues, and releases independent while giving you one place to clone, build, and play them all.

The goal is to provide a lightweight, extensible game center where you can:

- Browse and launch multiple C# games from one workspace
- Keep each game's source isolated and independently versioned
- Share common tooling, build scripts, and documentation across games

---

## Game Central Website

The Game Central landing page is published with GitHub Pages:

**Website:** https://funiswokodeneer.github.io/C-Sharp-Game-Centeral/

The Mad Libs preview link downloads the Windows x64 console app: [Download Mad Libs](https://github.com/FunisWokodeneer/C-Sharp-Game-Central/releases/latest/download/GameCentral-MadLibs-win-x64.zip). The release is built automatically from the C# console project by the `Release console app` GitHub Actions workflow. Extract the ZIP and run `MadLib.exe` in Windows Terminal or Command Prompt. No separate .NET installation is required.\n\nThe page is maintained in `site/`. The `Deploy Game Central website` GitHub Actions workflow publishes it when changes to `site/` or the workflow are pushed to `master`. You can also start a deployment manually from the repository's **Actions** tab using **Run workflow**.

---

## Features

- 🎮 **Multiple games in one place** — Each game is a self-contained submodule
- 🧩 **Modular design** — Add, remove, or update games without touching the others
- 🏗️ **.NET based** — Build and run with the .NET SDK
- 📦 **Submodule-friendly** — Standard `git submodule` workflow for updates
- 📖 **Extensible** — Clear conventions for adding new game projects

---

## Project Structure

```text
C#_Game_Centeral/
├── .gitmodules              # Submodule configuration
├── .gitignore               # Ignored files (build output, IDE, etc.)
├── LICENSE                  # Project license
├── README.md                # This file
├── C-Sharp-Mad-Lib/         # Submodule: Mad Libs word game
├── GameCollection/          # Submodule: shared game collection
└── MadLibs.Blazor/          # Submodule: Blazor Mad Libs web app
```

> **Note:** Submodule folders are not populated by a plain `git clone`. See [Cloning the Repository](#cloning-the-repository) to initialize them.

---

## Getting Started

### Prerequisites

- [.NET SDK](https://dotnet.microsoft.com/download) (version 6, 7, or 8)
- [Git](https://git-scm.com/) (for submodule management)
- A code editor such as [Visual Studio 2022+](https://visualstudio.microsoft.com/) or [VS Code](https://code.visualstudio.com/) with the C# Dev Kit

Verify your .NET installation:

```powershell
dotnet --version
```

### Cloning the Repository

Because this repo uses submodules, clone with `--recurse-submodules` so the nested game projects are downloaded automatically:

```powershell
git clone --recurse-submodules https://github.com/FunisWokodeneer/C-Sharp-Game-Centeral.git
cd C-Sharp-Game-Centeral
```

If you already cloned without `--recurse-submodules`, initialize and fetch them manually:

```powershell
git submodule init
git submodule update --recursive
```

### Building

From the repository root, build all submodule projects:

```powershell
dotnet build
```

Or build a specific game/submodule:

```powershell
dotnet build C-Sharp-Mad-Lib
dotnet build MadLibs.Blazor
```

### Running

Run a specific game from its submodule folder:

```powershell
dotnet run --project C-Sharp-Mad-Lib
dotnet run --project MadLibs.Blazor
```

Or open the solution in Visual Studio and press **F5**.

---

## Submodules

Each game in this center is a Git submodule. Common submodule commands:

| Task | Command |
|------|---------|
| Add a new submodule | `git submodule add <repository-url> <path>` |
| Initialize & fetch submodules | `git submodule update --init --recursive` |
| Update all submodules to latest | `git submodule update --remote --recursive` |
| Check submodule status | `git submodule status` |
| Remove a submodule | `git submodule deinit <path>` then `git rm <path>` |

When you clone this repository, remember to use `--recurse-submodules` or run `git submodule update --init` so the game folders are populated.

---

## Adding a New Game

To add a new C# game to the center:

1. Create the game in its own Git repository (or move an existing one there).
2. Add it as a submodule from the centeral repo root:

   ```powershell
   git submodule add <game-repo-url> <game-folder-name>
   ```

3. Commit the new `.gitmodules` entry and the submodule pointer:

   ```powershell
   git add .gitmodules <game-folder-name>
   git commit -m "Add <game-name> submodule"
   ```

4. (Optional) Add a build/run entry to the [Getting Started](#getting-started) section of this README.

Each game should ideally include its own `README.md`, `.gitignore`, and `.csproj` so it can build independently.

---

## Contributing

Contributions are welcome! Whether you're adding a new game, fixing a bug, or improving documentation:

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/your-feature`)
3. Commit your changes (`git commit -m "Add some feature"`)
4. Push to the branch (`git push origin feature/your-feature`)
5. Open a Pull Request

Please follow the existing project structure and include a `README.md` with any new game you add.

---

## License

This project is licensed under the [MIT License](LICENSE).

---

## Contact

- **Repository:** https://github.com/FunisWokodeneer/C-Sharp-Game-Centeral
- **Owner:** FunisWokodeneer

---

## Acknowledgments

- Built with [.NET](https://dotnet.microsoft.com/) and [C#](https://dotnet.microsoft.com/languages/csharp)
- Submodule workflow powered by [Git](https://git-scm.com/)
