# Lab 05 — CI/CD Pipeline: Security Gates & Azure Deploy

## Objective
Complete a partial GitHub Actions CI/CD workflow, add security gates (Semgrep + OWASP
Dependency-Check), deploy SecureNotes to Azure App Service, and configure branch
protection — all using Copilot Chat.

## Time
35 minutes (Part A: 10 min | Part B: 15 min | Part C: 10 min)

## Files Provided

| File | Purpose |
|------|---------|
| `.github/workflows/ci.yml` | Partial workflow — has TODO placeholders to complete |
| `Dockerfile` | Empty — Copilot generates it (bonus) |
| `prompts.md` | Exact prompts for all parts |

## Part A: Complete the Security Pipeline (10 min)

1. Open `.github/workflows/ci.yml`
2. Read all the `# TODO` comments — understand what each job needs
3. Open Copilot Chat — use **Prompt A1** (paste the partial YAML)
4. Review the output — check that all 7 stages are present
5. Paste the completed YAML back into `ci.yml`
6. Update `APP_NAME` in the YAML env section to your Azure App Service name

**Check your YAML has all 7 stages:**
- [ ] `dotnet restore` and `dotnet build --configuration Release`
- [ ] `dotnet test --no-build` — unit tests must pass
- [ ] Semgrep SAST using `semgrep/semgrep-action@v1` with `config: auto`
- [ ] OWASP Dependency-Check with `--failOnCVSS 7`
- [ ] `dotnet publish` to build the release artifact
- [ ] `azure/webapps-deploy@v3` — deploys on main branch only
- [ ] Smoke test: `curl --fail https://APP_NAME.azurewebsites.net/health`

## Part B: Deploy, Break It, Fix It (15 min)

1. Commit the completed pipeline:
   ```bash
   git add .github/
   git commit -m "ci: add secure CI/CD pipeline"
   git push origin main
   ```
2. Watch the pipeline run: GitHub → Actions tab
3. **BREAK IT**: Add this line to any controller method, commit and push:
   ```csharp
   var sql = "SELECT * FROM Notes WHERE Id = " + id;  // deliberate Semgrep violation
   ```
4. Watch the Semgrep stage fail — the deploy is blocked automatically
5. **FIX IT**: Remove the violation, commit and push
6. Watch all stages pass — app deploys to Azure App Service
7. Open `https://[YOUR-APP].azurewebsites.net/health` — confirm `{"status":"ok"}`

## Part C: Branch Protection (10 min)

1. GitHub repo → Settings → Branches → Add branch protection rule
2. Branch name pattern: `main`
3. Enable:
   - ☑ Require a pull request before merging
   - ☑ Require status checks to pass: `build-and-secure`
   - ☑ Do not allow bypassing the above settings
4. Try to push directly to main — confirm it is now blocked

## Expected Output

- Completed `ci.yml` with all 7 security stages
- Pipeline runs green end-to-end
- App deployed and live at your Azure App Service URL
- Branch protection enabled — no direct push to main

## Common Mistakes

- **YAML indentation**: if the pipeline fails to parse, ask Copilot: "Fix the YAML indentation in this workflow file"
- **APP_NAME**: must match your exact Azure Web App name in the portal — no spaces
- **AZURE_WEBAPP_PUBLISH_PROFILE secret**: download from App Service → Overview → Get publish profile → add to GitHub repo Secrets
- **Semgrep action token**: `SEMGREP_APP_TOKEN` is optional — the scan works without it
- **OWASP Dependency-Check takes 3-5 min**: do not cancel — it is downloading the NVD database
