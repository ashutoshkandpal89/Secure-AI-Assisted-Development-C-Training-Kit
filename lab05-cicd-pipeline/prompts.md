# Lab 05 — CI/CD Pipeline Prompt Reference

Copy each prompt into Copilot Chat.
Log every result in `prompt-log.md`.

---

## Part A: Complete the GitHub Actions Workflow

### Prompt A1 — Complete the Pipeline YAML (Copilot Chat)

```
This is a partial GitHub Actions CI/CD workflow for an ASP.NET Core 8 application.
Complete ALL TODO items. This is a security-focused pipeline.

Requirements — complete these stages IN ORDER:

Stage 1 — Restore & Build:
  - dotnet restore
  - dotnet build --configuration Release --no-restore

Stage 2 — Test:
  - dotnet test tests/SecureNotes.Tests/ --no-build --verbosity normal

Stage 3 — Semgrep SAST (SECURITY GATE):
  - Use: semgrep/semgrep-action@v1
  - config: auto
  - This stage MUST fail the pipeline on ERROR severity findings

Stage 4 — OWASP Dependency Check (SECURITY GATE):
  - Use: dependency-check/Dependency-Check_Action@main
  - project: SecureNotes
  - path: .
  - format: HTML
  - args: --failOnCVSS 7
  - Upload the HTML report as an artifact named "dependency-check-report"

Stage 5 — Publish:
  - dotnet publish src/SecureNotes.Api/SecureNotes.Api.csproj --configuration Release -o ./publish

Stage 6 — Deploy to Azure App Service:
  - Only runs on push to main branch (not on pull_request)
  - Use: azure/webapps-deploy@v3
  - app-name from env.APP_NAME
  - publish-profile from secrets.AZURE_WEBAPP_PUBLISH_PROFILE
  - package: ./publish

Stage 7 — Smoke Test:
  - Only runs on push to main
  - sleep 30 (wait for app to start)
  - curl --fail --retry 3 https://${{ env.APP_NAME }}.azurewebsites.net/health

Keep all existing structure. Do not remove any existing steps.

Partial workflow:
[PASTE contents of .github/workflows/ci.yml here]
```

---

### Prompt A2 — Add Secrets Management Documentation (Copilot Chat)

```
Add a comment block at the top of this GitHub Actions workflow that documents
all secrets and variables that must be configured before the pipeline will work.

For each secret or variable:
1. Name (e.g., AZURE_WEBAPP_PUBLISH_PROFILE)
2. Where to get it (e.g., "Download from App Service → Overview → Get publish profile")
3. Where to add it (e.g., "GitHub repo → Settings → Secrets and variables → Actions")
4. Whether it is required or optional

Required secrets for this workflow:
- AZURE_WEBAPP_PUBLISH_PROFILE (required for deploy)
- SEMGREP_APP_TOKEN (optional — enables Semgrep dashboard)

Required env variables (update in the env: block):
- APP_NAME: your Azure Web App name

Add as a YAML comment block at the very top of the workflow file.
```

---

### Prompt A3 — Verify Your Pipeline (Copilot Chat)

```
Review this GitHub Actions workflow for a .NET 8 application and identify:

1. Any missing security gates (Semgrep, dependency check, secret scanning)
2. Any steps that will fail due to missing secrets or wrong configuration
3. Whether the smoke test will correctly fail the pipeline if the app is unhealthy
4. Whether the deploy is correctly restricted to the main branch only
5. Any YAML syntax or indentation issues

[PASTE your completed ci.yml]
```

---

## Part B: Deliberate Break-and-Fix Exercise

### What to add (creates a Semgrep ERROR finding):
```csharp
// Add this line to any controller method before committing:
var sql = "SELECT * FROM Notes WHERE Id = " + id;
// This will be caught by Semgrep rule: csharp.lang.security.sqli
```

### What you should see:
```
✗  Semgrep SAST       — FAILED
   Finding: csharp.lang.security.sqli
   Line: var sql = "SELECT * FROM Notes WHERE Id = " + id;
   The pipeline is blocked. Deploy did not happen.
```

### Fix (remove the violation):
```csharp
// Remove the SQL concatenation line entirely
// Commit with: git commit -m "fix: remove SQL injection violation"
```

---

## Part C: Branch Protection

### Steps to enable (no Copilot needed):

```
GitHub repo → Settings → Branches → Add branch protection rule

Branch name pattern: main

Enable these settings:
  ☑  Require a pull request before merging
  ☑  Require status checks to pass before merging
       Add required check: build-and-secure
  ☑  Require branches to be up to date before merging
  ☑  Do not allow bypassing the above settings

Click "Create" or "Save changes"
```

### Verify branch protection works:
```bash
# Try pushing directly to main — should be rejected
git checkout main
echo "test" >> README.md
git add . && git commit -m "test direct push"
git push origin main
# Expected: error: GH006: Protected branch update failed
```

---

## Bonus: Generate Dockerfile (if time allows)

### Prompt D1 — Multi-Stage Dockerfile (Copilot Chat)

```
Generate a production-ready multi-stage Dockerfile for an ASP.NET Core 8 application.

Stage 1 — Build:
  FROM mcr.microsoft.com/dotnet/sdk:8.0 AS builder
  - WORKDIR /app
  - Copy .csproj files first (enables Docker layer caching for NuGet restore)
  - Run dotnet restore
  - Copy remaining source
  - Run dotnet publish --configuration Release -o /app/publish

Stage 2 — Runtime:
  FROM mcr.microsoft.com/dotnet/aspnet:8.0
  - WORKDIR /app
  - Create a non-root user: addgroup --system appgroup && adduser --system appuser --ingroup appgroup
  - Copy published output from builder stage
  - Switch to appuser (never run as root in production)
  - EXPOSE 8080
  - HEALTHCHECK: CMD curl --fail http://localhost:8080/health || exit 1
  - ENTRYPOINT ["dotnet", "SecureNotes.Api.dll"]
```

---

## prompt-log.md Template

| Turn | Prompt (brief) | Result Quality (1–5) | Issues found / fixed |
|------|---------------|---------------------|----------------------|
| A1 — Complete pipeline | | | |
| A2 — Secrets docs | | | |
| A3 — Verify pipeline | | | |
| D1 — Dockerfile (bonus) | | | |

**Pipeline Run Results:**

| Stage | First Run | After Break | After Fix |
|-------|-----------|-------------|-----------|
| Build | ☐ Pass ☐ Fail | — | — |
| Test | ☐ Pass ☐ Fail | — | — |
| Semgrep SAST | ☐ Pass ☐ Fail | ☐ BLOCKED | ☐ Pass |
| OWASP Dep Check | ☐ Pass ☐ Fail | — | — |
| Deploy | ☐ Pass ☐ Fail | ☐ Skipped | ☐ Pass |
| Smoke Test | ☐ Pass ☐ Fail | ☐ Skipped | ☐ Pass |

**App Service URL:** `https://______________________.azurewebsites.net/health`
