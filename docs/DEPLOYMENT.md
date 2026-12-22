# ArenaFit — Deployment & Migration Guide

> **Note:** Azure deployment was skipped with instructor permission. The GitHub Actions pipeline (`.github/workflows/ci-cd.yml`) runs `build-and-test` and `docker-publish` (pushing the container image to GitHub Container Registry `ghcr.io`). The Azure App Service & Azure SQL sections below are retained as a reference if cloud deployment is enabled later.

## 1. Architecture Overview
- **CI/CD:** GitHub Actions (`.github/workflows/ci-cd.yml`) builds, tests, generates `db-migration-script`, and pushes the Docker image to GitHub Container Registry (`ghcr.io`).
- **Local / Container Runtime:** Docker Compose (`docker-compose.yml`) runs the ASP.NET Core container (`web`) alongside SQL Server 2022 (`db`).
- **Production Migrations (Reference):** **Never** run automatically at app startup in Production (`RUN_MIGRATIONS_ON_STARTUP=false`). Apply `migrations.sql` manually after taking a database backup.

---

## 2. Azure Provisioning Steps

1. **Create Resource Group:** e.g. `rg-arenafit-prod` in a nearby region (e.g. `UAE North` or `Central India`).
2. **Create Azure SQL Server & Database:**
   - Server: `sql-arenafit-prod`, enable **Allow Azure services and resources to access this server**.
   - Database: `SportsStoreDb`.
3. **Create Azure App Service (Linux Container):**
   - OS: **Linux**, Publish: **Container**, Pricing Plan: **B1 (Basic)**.
   - Image source: GitHub Container Registry (`ghcr.io/<owner>/<repo>:latest` initially; CI/CD updates it to the commit SHA tag).
   - Ensure the GHCR package visibility is set to **Public** (or configure `DOCKER_REGISTRY_SERVER_*` credentials).
4. **Download Publish Profile:**
   - In Azure Portal -> App Service -> **Get publish profile**, download the `.PublishSettings` XML (never commit it to Git!).

---

## 3. Azure App Service Configuration

### Application Settings
| Name | Value | Notes |
| :--- | :--- | :--- |
| `ASPNETCORE_ENVIRONMENT` | `Production` | Enables HSTS, security headers, friendly 404/500 pages |
| `WEBSITES_PORT` | `8080` | Matches `EXPOSE 8080` in `Dockerfile` |
| `WEBSITES_ENABLE_APP_SERVICE_STORAGE` | `true` | Persists `/home` across container restarts |
| `UPLOAD_PATH` | `/home/uploads` | Persistent folder for admin-uploaded product photos |
| `ADMIN_EMAIL` | *(your admin email)* | Used by `DbSeeder` on first boot if admin does not exist |
| `ADMIN_PASSWORD` | *(strong password)* | Used by `DbSeeder` on first boot |
| `RUN_MIGRATIONS_ON_STARTUP` | `false` | Disables automatic EF Core migrations in Production |

### Connection Strings
| Name | Value | Type |
| :--- | :--- | :--- |
| `DefaultConnection` | `Server=tcp:<server>.database.windows.net,1433;Initial Catalog=SportsStoreDb;User ID=<user>;Password=<password>;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;` | `SQLAzure` |

---

## 4. GitHub Repository Setup
1. **Environment:** Create a GitHub Environment named `production` and add yourself (or a teammate) as a **Required Reviewer** so deployments pause for approval.
2. **Secret:** `AZURE_WEBAPP_PUBLISH_PROFILE` = contents of the downloaded `.PublishSettings` file.
3. **Variables:**
   - `AZURE_WEBAPP_NAME` = your Azure App Service name (e.g. `app-arenafit-prod`)
   - `AZURE_WEBAPP_URL` = your App Service base URL without trailing slash (e.g. `https://app-arenafit-prod.azurewebsites.net`)

---

## 5. Production Database Migration Procedure
1. Open the completed GitHub Actions workflow run and download the **`db-migration-script`** artifact (`migrations.sql`).
2. In Azure Portal -> Azure SQL Database -> **Backups** (or Export BACPAC), verify a recent restore point or take a manual backup.
3. Open **Azure Data Studio**, **SSMS**, or **Azure Portal Query Editor**, connect to `SportsStoreDb`, and execute `migrations.sql`. Because it was generated with `--idempotent`, EF Core checks `__EFMigrationsHistory` and applies only new migrations.
4. Approve the pending `deploy` job in the GitHub Actions `production` environment.
5. Verify the smoke test passes (`GET <AZURE_WEBAPP_URL>/health` returns HTTP `200`).

---

## 6. Rollback Procedure
- **Application Rollback:** Re-run the previous green GitHub Actions workflow (or in Azure Portal -> Deployment Center, point the container tag back to the previous commit SHA).
- **Database Rollback:** Restore Azure SQL Database to the pre-deployment point-in-time backup taken in Step 2.
