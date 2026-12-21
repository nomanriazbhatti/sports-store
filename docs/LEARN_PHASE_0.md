# Phase 0 Learning Guide — Repository Scaffolding

## 1. What We Built and Why (Plain-English Explanation)

Before writing any business logic or database code, a professional software project needs a clean, organized "skeleton" (scaffolding). Think of this like setting up the foundation, rooms, and filing cabinets of a house before moving furniture in.

In Phase 0, we:
1. **Initialized Git** on the `main` branch and created a feature branch (`feature/phase-0-scaffolding`) so every change has a clear history.
2. **Created `.gitignore` and `.env.example`** so compiled files (`bin/`, `obj/`), uploaded images, and secret passwords are never accidentally pushed to GitHub.
3. **Created `SportsStore.sln`** (the solution) containing two projects:
   - `src/SportsStore.Web` — the actual ASP.NET Core MVC website that customers and admins will use.
   - `tests/SportsStore.Tests` — an xUnit test project that references `SportsStore.Web` so we can automatically test our code.
4. **Organized `SportsStore.Web` into clean folders** (`Models/Entities`, `ViewModels`, `Services`, `Data`, `Areas/Admin`, `Infrastructure`, etc.) so code stays easy to find and explain.
5. **Created documentation files** (`docs/PROJECT_SPEC.md`, `docs/PROGRESS.md`, `docs/DECISIONS.md`, `README.md`) to track requirements, progress, and technical decisions.

---

## 2. Files Created or Changed

| File / Folder | One-Line Purpose |
|---|---|
| `.gitignore` | Tells Git to ignore build outputs (`bin/`, `obj/`), IDE files, `.env`, publish profiles, and user uploads. |
| `.editorconfig` | Keeps code formatting (indentation, UTF-8, line endings) consistent across editors. |
| `.env.example` | Template of required environment variables (with placeholder passwords) for developers to copy to `.env`. |
| `README.md` | Project overview skeleton with tech stack, quick-start commands, and folder structure. |
| `SportsStore.sln` | Visual Studio / .NET solution file grouping `SportsStore.Web` and `SportsStore.Tests`. |
| `src/SportsStore.Web/SportsStore.Web.csproj` | Project configuration for the MVC web app targeting `.NET 10` with nullable reference types enabled. |
| `src/SportsStore.Web/appsettings.json` | Non-secret application defaults (`Store` delivery fee/threshold and `UploadPath`). |
| `src/SportsStore.Web/` subfolders + `.gitkeep` | Empty architecture folders (`Areas/Admin`, `Data`, `Infrastructure`, `Models`, `Services`, `ViewModels`, `wwwroot/uploads`) preserved in Git. |
| `tests/SportsStore.Tests/SportsStore.Tests.csproj` | xUnit test project targeting `.NET 10` with a project reference to `SportsStore.Web`. |
| `docs/PROJECT_SPEC.md` | Exact copy of the project specification for reference before every phase. |
| `docs/PROGRESS.md` | Checklist tracking completion of Phases 0 through 10. |
| `docs/DECISIONS.md` | Log of engineering decisions and trade-offs made during the project. |
| `docs/LEARN_PHASE_0.md` | This beginner-friendly guide explaining Phase 0. |

---

## 3. Key Concepts Explained Simply

- **Solution (`.sln`) vs. Project (`.csproj`):** A *project* produces one output (like a website or a test suite). A *solution* is a container that groups related projects together so `dotnet build` and `dotnet test` can build and test everything at once.
- **MVC (Model–View–Controller):** A pattern that splits a web app into three parts: **Models** (data and rules), **Views** (HTML/Razor pages the user sees), and **Controllers** (handle browser requests and connect Models to Views).
- **Nullable Reference Types (`<Nullable>enable</Nullable>`):** A C# compiler feature that warns you if a variable might be `null` before you use it, preventing common `NullReferenceException` crashes.
- **`.gitignore` and `.env.example`:** Passwords and connection strings should never be saved in Git. `.gitignore` blocks `.env` from being committed, while `.env.example` safely documents which variables are needed using fake placeholder values.
- **Git Feature Branching (`feature/...` + `--no-ff` merge):** Instead of committing messy work directly to `main`, you build each phase on its own `feature/` branch and merge it cleanly into `main` with `--no-ff` (no fast-forward), which preserves a clear milestone commit in Git history.

---

## 4. Likely Instructor Questions & Model Answers

1. **Q: Why do you have both `src/SportsStore.Web` and `tests/SportsStore.Tests` inside `SportsStore.sln`?**
   **A:** Separating the web app (`src/`) from automated tests (`tests/`) keeps test code out of production builds while allowing `SportsStore.Tests` to reference `SportsStore.Web` and test its services directly.

2. **Q: Where are your database password and connection string stored? Why aren't they in `appsettings.json`?**
   **A:** `appsettings.json` is committed to Git, so storing passwords there would expose secrets. Instead, secrets live in `.env` (gitignored) for Docker or `dotnet user-secrets` for local development, and `.env.example` shows the required variable names with placeholders.

3. **Q: What does `<Nullable>enable</Nullable>` in `.csproj` do?**
   **A:** It turns on C# nullable reference type analysis at compile time, forcing us to explicitly mark optional properties with `?` (like `string?`) and helping catch potential null-reference bugs early.

4. **Q: Why did you create folders like `Services/`, `ViewModels/`, and `Areas/Admin/` right away?**
   **A:** Separating `Models/Entities` (database tables), `ViewModels` (form/page data), `Services` (business logic), and `Areas/Admin` (admin-only features) keeps controllers thin and enforces clean architecture from day one.

5. **Q: Why did you use `git merge --no-ff` when merging your feature branch into `main`?**
   **A:** `--no-ff` creates a dedicated merge commit even if `main` had no other changes, which keeps the feature branch's history grouped and clearly shows when each phase was completed.

---

## 5. Manual Test Script (Click-by-Click)

1. Open a terminal in the repository root folder (`maam samra`).
2. Run `dotnet build SportsStore.sln` and verify it finishes with **0 Error(s)**.
3. Run `dotnet test SportsStore.sln` and verify the sample test in `SportsStore.Tests` passes (**Passed: 1, Failed: 0**).
4. Run `dotnet run --project src/SportsStore.Web`.
5. Look at the terminal output for a line like `Now listening on: http://localhost:5xxx` (or `https://localhost:7xxx`).
6. Hold `Ctrl` and click that URL (or copy and paste it into your browser).
7. Verify the default ASP.NET Core MVC welcome page loads in the browser with a **Home** and **Privacy** link in the top navigation bar.
8. Return to the terminal and press `Ctrl + C` to stop the web server.
