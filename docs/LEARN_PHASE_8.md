# Phase 8 Learning Guide — Docker & Docker Compose

## 1. Plain-English Overview
In Phase 8, we packaged ArenaFit into a **Docker container** and wired it up with SQL Server 2022 in **`docker-compose.yml`**:
- **Multi-stage `Dockerfile`:** Stage 1 (`mcr.microsoft.com/dotnet/sdk:10.0`) restores NuGet packages and publishes a Release build; Stage 2 (`mcr.microsoft.com/dotnet/aspnet:10.0`) copies only the compiled output into a lean runtime image listening on port `8080`.
- **`.dockerignore`:** Keeps `.git`, `bin/`, `obj/`, `.env`, and `docs/` out of the Docker build context so builds are fast and secrets are never baked into an image.
- **`docker-compose.yml`:** Starts `db` (SQL Server 2022 with healthcheck and `sqlserver_data` volume) and `web` (built from `Dockerfile`, waiting for `db` to be healthy, mounting `web_uploads` at `/app/uploads`, and running migrations + seeding on startup).

---

## 2. Files Created or Changed

| File | Purpose |
| :--- | :--- |
| `Dockerfile` | Multi-stage .NET 10 build and ASP.NET Core runtime image exposing port 8080 |
| `.dockerignore` | Excludes `.git`, `bin/`, `obj/`, `.env`, and local uploads from Docker build context |
| `docker-compose.yml` | Orchestrates `web` and `db` services with healthcheck, volumes, and `.env` injection |
| `docs/DECISIONS.md` | Documents the root-user trade-off for Azure `/home/uploads` storage compatibility |

---

## 3. Key Concepts Explained Simply

- **Multi-Stage Build:** We use the big .NET SDK (~800 MB) only to compile the app, then copy `/app/publish` into the much smaller ASP.NET Runtime image (~220 MB).
- **Layer Caching (`COPY *.csproj` first):** Docker caches each instruction. Copying `.csproj` files and running `dotnet restore` *before* copying all `.cs` files means changing a controller doesn't force Docker to re-download NuGet packages.
- **`depends_on: condition: service_healthy`:** Ensures `web` waits until SQL Server is actually accepting connections (`sqlcmd -C -Q 'SELECT 1'`) before starting.
- **Named Volumes (`sqlserver_data`, `web_uploads`):** Persist database files and uploaded product images even if you recreate the containers.

---

## 4. 5 Likely Instructor Questions & Model Answers

1. **Q: Why use a multi-stage `Dockerfile` instead of a single `sdk` image?**
   **A:** A single SDK image is much larger and includes compilers/tools unnecessary in production. Multi-stage builds produce a smaller, faster, and more secure runtime image.
2. **Q: Why does `web` use `Server=db,1433` in Docker Compose instead of `localhost,1433`?**
   **A:** Inside a container, `localhost` refers to the `web` container itself. Docker Compose creates a virtual network where services reach each other by service name (`db`).
3. **Q: Why is `.env` listed in `.gitignore` and `.dockerignore`?**
   **A:** So database and admin passwords are never committed to Git or baked into the Docker image.
4. **Q: Why did you keep `RUN_MIGRATIONS_ON_STARTUP=true` in Docker Compose?**
   **A:** For local/Compose convenience so the container is ready on first boot, whereas in Azure Production it must be `false` and migrations are applied manually via the CI/CD SQL script after a backup.
5. **Q: Why didn't you switch to a non-root user in `Dockerfile`?**
   **A:** Azure App Service mounts `/home/uploads` with root permissions; a non-root container user would get permission denied when admins upload product photos.

---

## 5. Manual Test Script
1. Copy `.env.example` to `.env` and set strong passwords.
2. Run `docker compose up --build -d`.
3. Run `docker compose ps` and confirm both `db` and `web` are running.
4. Open `http://localhost:8080/health` and confirm it returns `Healthy`.
5. Open `http://localhost:8080/` and browse products, or log in as Admin using the credentials from `.env`.
