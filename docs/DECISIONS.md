# Architecture & Design Decisions

This file records technical decisions made during development so they are easy to explain during the live demo.

## Phase 0 Decisions

1. **Classic `.sln` format (`SportsStore.sln`) on .NET 10 SDK**
   - **Context:** .NET 10's `dotnet new sln` defaults to the newer XML `.slnx` format.
   - **Decision:** Used `dotnet new sln -n SportsStore -f sln` so the repository has `SportsStore.sln` as specified in Section 3 and remains compatible with all Visual Studio and CLI tooling.

2. **`.gitkeep` files in empty architecture folders**
   - **Context:** Git does not track empty directories, and Phase 0 requires establishing the full `SportsStore.Web` folder structure (`Areas/Admin`, `Models/Entities`, `Services`, `Data`, `Infrastructure`, `wwwroot/uploads`, etc.).
   - **Decision:** Added `.gitkeep` placeholder files in currently empty folders (including `wwwroot/uploads/.gitkeep` with an exception in `.gitignore`) so the directory structure is preserved in Git. These can be left or removed once `.cs` files are added to each folder in later phases.

3. **Non-secret `Store` settings in `appsettings.json`**
   - **Context:** Delivery fee (Rs. 250), free delivery threshold (Rs. 10,000), and `UploadPath` (`wwwroot/uploads`) are non-sensitive application defaults.
   - **Decision:** Placed them in `appsettings.json` while keeping `ConnectionStrings` and admin credentials completely out of `appsettings.json` (supplied via `user-secrets` or `.env` environment variables).
