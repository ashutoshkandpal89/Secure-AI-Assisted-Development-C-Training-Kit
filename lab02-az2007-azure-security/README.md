# Lab 02 — AZ-2007: Azure Key Vault, RBAC & Threat Modelling

## Objective
Use a structured Copilot Chat sequence to configure Azure Key Vault with Managed Identity,
apply RBAC least-privilege, and threat-model SecureNotes using STRIDE — fixing Gaps 1 & 2.

## Time
35 minutes (Part A: 20 min | Part B: 15 min)

## Files Provided

| File | Purpose |
|------|---------|
| `src/main/csharp/SecureNotes/Program.cs` | Has TODO placeholders for Key Vault wiring |
| `appsettings.json` | Contains GAP 1 (DB conn string) and GAP 2 (JWT secret) |
| `prompts.md` | Exact Copilot prompts for all parts |
| `requirement.md` | Azure resource requirements for this lab |

## Part A: Azure Key Vault + Managed Identity (20 min)

1. Open `appsettings.json` — spot GAP 1 and GAP 2 (hardcoded secrets)
2. Open `Program.cs` — read all TODO comments
3. Open Copilot Chat
4. Use **Prompt A1** from `prompts.md` to generate the Key Vault configuration code
5. Paste into `Program.cs` at the TODO marker
6. Use **Prompt A2** to generate the updated `appsettings.json` (Key Vault URI only, no secrets)
7. Run through the Azure CLI commands in `requirement.md` to provision resources

**Check your changes:**
- [ ] `Program.cs` calls `AddAzureKeyVault()` using `DefaultAzureCredential`
- [ ] `appsettings.json` contains `KeyVaultUrl` but NO connection strings or secrets
- [ ] App starts and reads secrets from Key Vault (check the startup logs)

## Part B: STRIDE Threat Model (15 min)

1. Open `prompts.md` → Part B prompts
2. Open Copilot Chat — use **Prompt B1** (paste the SecureNotes architecture description)
3. Fill in the STRIDE table in `prompt-log.md` using Copilot's output
4. Use **Prompt B2** to ask Copilot which AZ-2007 controls mitigate each threat

## Expected Output

- `Program.cs` with Key Vault configuration wired and compiling
- `appsettings.json` with secrets removed (Key Vault URI only)
- Completed STRIDE table in `prompt-log.md`
- Completed `prompt-log.md` with turn-by-turn results

## Common Mistakes

- **Key Vault URL must end with `/`** — `https://kv-name.vault.azure.net/` not without slash
- **Managed Identity not enabled**: App Service → Identity → System Assigned → ON (do this before role assignment)
- **Wrong role**: Use `Key Vault Secrets User` — NOT `Key Vault Administrator`
- **DefaultAzureCredential locally**: uses your `az login` identity — run `az login` first
