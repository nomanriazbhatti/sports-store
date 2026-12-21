# NR Fitness Zone (SportsStore)

An ASP.NET Core MVC (.NET 10) e-commerce web application for **NR Fitness Zone** — an online sports and fitness equipment store for Pakistan (Cash on Delivery, PKR currency).

> **Status:** Phase 0 (Repository Scaffolding) complete. Full documentation will be expanded as phases progress.

## Tech Stack
- ASP.NET Core MVC (.NET 10, C#, nullable reference types enabled)
- Entity Framework Core 10 + Microsoft SQL Server (Code-First)
- ASP.NET Core Identity (Roles: `Admin`, `Customer`)
- Bootstrap 5, Bootstrap Icons, Razor Views, jQuery Validation
- xUnit + EF Core SQLite (in-memory) for automated tests
- Docker, Docker Compose, GitHub Actions, Azure App Service & Azure SQL Database

## Quick Start (Current Phase)
```bash
dotnet build SportsStore.sln
dotnet test SportsStore.sln
dotnet run --project src/SportsStore.Web
```

## Project Structure
- `src/SportsStore.Web` — ASP.NET Core MVC web application
- `tests/SportsStore.Tests` — xUnit automated test suite
- `docs/` — Project specification, progress tracker, architecture decisions, and phase learning guides
