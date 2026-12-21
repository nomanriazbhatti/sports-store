# Phase 9 Learning Guide — GitHub Actions CI/CD & Azure Deployment

## 1. Plain-English Overview
In Phase 9, we automated building, testing, container publishing, and Azure deployment using **GitHub Actions** (`.github/workflows/ci-cd.yml`) and documented the full Azure production setup in `docs/DEPLOYMENT.md`:
1. **`build-and-test` job:** Runs on every push/PR to `main`. Restores, builds in Release, runs all xUnit tests (uploading `.trx` test results), and generates an **idempotent** SQL migration script (`db-migration-script`).
2. **`docker-publish` job:** Runs on pushes to `main`. Builds the multi-stage Docker image and pushes it to GitHub Container Registry (`ghcr.io`) tagged with both the commit SHA and `latest`.
3. **`deploy` job:** Targets the `production` GitHub Environment (supporting manual approval), deploys the SHA-tagged container to Azure App Service, and runs a `/health` smoke test with retries.

---

## 2. Files Created or Changed

| File | Purpose |
| :--- | :--- |
| `.github/workflows/ci-cd.yml` | 3-stage CI/CD pipeline (`build-and-test`, `docker-publish`, `deploy`) |
| `docs/DEPLOYMENT.md` | Azure App Service + Azure SQL setup, app settings table, migration & rollback procedures |

---

## 3. Key Concepts Explained Simply

- **Idempotent Migration Script (`--idempotent`):** Generates SQL wrapped in `IF NOT EXISTS (SELECT * FROM [__EFMigrationsHistory] ...)`, so running it on a database that already has older migrations safely applies only the new ones.
- **Immutable SHA Image Tags:** Deploying `ghcr.io/...:<commit-sha>` instead of `:latest` ensures Azure pulls the exact build that passed tests and makes rollbacks deterministic.
- **GitHub Environment (`production`):** Lets you require manual reviewer approval before the `deploy` job touches production.

---

## 4. 5 Likely Instructor Questions & Model Answers

1. **Q: Why don't you run `db.Database.MigrateAsync()` automatically in Production?**
   **A:** Automatic migrations at startup can lock tables or fail mid-boot if multiple instances start. Instead, CI generates `migrations.sql` (`--idempotent`) so we can back up Azure SQL first and apply it deliberately.
2. **Q: What happens if a pull request breaks a unit test?**
   **A:** `build-and-test` fails, uploads the `.trx` report, and blocks `docker-publish` and `deploy` from running.
3. **Q: How does the pipeline verify the deployed container actually started?**
   **A:** The `deploy` job curls `${{ vars.AZURE_WEBAPP_URL }}/health` up to 12 times and fails the deployment if it does not receive HTTP `200`.
4. **Q: Why is `WEBSITES_ENABLE_APP_SERVICE_STORAGE=true` required in Azure?**
   **A:** Without it, `/home/uploads` is ephemeral and admin-uploaded product photos would disappear whenever Azure restarts or scales the container.
5. **Q: Where are Azure credentials stored?**
   **A:** In GitHub Secrets (`AZURE_WEBAPP_PUBLISH_PROFILE`) and Variables (`AZURE_WEBAPP_NAME`, `AZURE_WEBAPP_URL`), never in the repository.

---

## 5. Manual Verification Steps
1. Push the repository to GitHub (see `docs/HUMAN_TODO.md`).
2. Open the **Actions** tab on GitHub and watch `build-and-test` pass and produce the `test-results` and `db-migration-script` artifacts.
3. After configuring Azure + GitHub `production` environment, approve `deploy` and verify `/health` returns `200`.
