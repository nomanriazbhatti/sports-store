# Human To-Do Checklist (External & Manual Steps)

Everything below requires your GitHub/Azure credentials, local `.env` secrets, or manual grading deliverables:

1. **Create `.env` for Local Docker Compose (if not already present):**
   - Copy `.env.example` to `.env` and replace `CHANGE_ME_*` with strong passwords. Never commit `.env`.
2. **Create a GitHub Repository and Push All Branches:**
   ```bash
   git remote add origin https://github.com/<your-username>/<your-repo>.git
   git push -u origin main
   git push origin --all
   ```
3. **Create Azure Resources:**
   - Resource Group (e.g. `rg-arenafit-prod`)
   - Azure SQL Server & Azure SQL Database (`SportsStoreDb`)
   - Azure App Service (**Linux**, **Container**, **B1** plan)
4. **Configure Azure App Service Settings & Connection String:**
   - Application Settings:
     - `ASPNETCORE_ENVIRONMENT` = `Production`
     - `WEBSITES_PORT` = `8080`
     - `WEBSITES_ENABLE_APP_SERVICE_STORAGE` = `true`
     - `UPLOAD_PATH` = `/home/uploads`
     - `ADMIN_EMAIL` = *(your admin email)*
     - `ADMIN_PASSWORD` = *(your strong admin password)*
     - `RUN_MIGRATIONS_ON_STARTUP` = `false`
   - Connection String:
     - Name: `DefaultConnection`, Type: `SQLAzure`, Value: *(your Azure SQL connection string)*
5. **Download Azure Publish Profile:**
   - In Azure Portal -> App Service -> **Get publish profile** (keep it private; never commit it).
6. **Configure GitHub Repository Secrets, Variables & Environment:**
   - Secret: `AZURE_WEBAPP_PUBLISH_PROFILE` = contents of the `.PublishSettings` file.
   - Variable: `AZURE_WEBAPP_NAME` = your Azure App Service name.
   - Variable: `AZURE_WEBAPP_URL` = `https://<your-app-name>.azurewebsites.net`.
   - Environment: create `production` and add yourself as a **Required Reviewer**.
7. **Make GHCR Package Public:**
   - After the first `docker-publish` run, go to GitHub -> Packages -> your `sportsstore` container package -> Package settings -> Change visibility to **Public** (so Azure App Service can pull it without extra registry credentials).
8. **Apply Production Database Migration & Approve Deployment:**
   - Download the `db-migration-script` artifact (`migrations.sql`) from the GitHub Actions run.
   - Back up your Azure SQL database, then run `migrations.sql` against `SportsStoreDb`.
   - Approve the `deploy` job in the `production` GitHub Environment and verify `/health` returns `200`.
9. **Complete Assignment Deliverables:**
   - Take the required screenshots and add them to `README.md` / your report.
   - Execute the manual browser checks in `docs/TESTING_REPORT.md` and fill in the `Pending` rows.
   - Write your final university submission report using `docs/FINAL_REPORT.md` and `docs/LEARN_PHASE_*.md`.
