# Lab 02 — Azure Security Prompt Reference

Copy these prompts into Copilot Chat IN ORDER for each part.
Log every prompt + result in `prompt-log.md`.

---

## Part A: Key Vault + Managed Identity

### Prompt A1 — Generate Key Vault Configuration Code (Copilot Chat)

```
You are a senior C# Azure security engineer.

Generate the Azure Key Vault configuration block for ASP.NET Core 8 Program.cs.

Requirements:
- Read KeyVaultUrl from builder.Configuration["KeyVaultUrl"]
- Skip Key Vault setup if KeyVaultUrl is null or empty (local dev without Key Vault)
- Use DefaultAzureCredential from Azure.Identity (automatically uses Managed Identity in Azure, developer credentials locally)
- Call builder.Configuration.AddAzureKeyVault(uri, credential)
- Add using statements for: Azure.Identity and Azure.Extensions.AspNetCore.Configuration.Secrets

The block should go BEFORE any services are registered.
Show only the Key Vault block — not the full Program.cs.
```

---

### Prompt A2 — Generate Secure appsettings.json (Copilot Chat)

```
Generate a production-safe appsettings.json for an ASP.NET Core 8 application
that uses Azure Key Vault for all secrets.

Rules:
- Include: KeyVaultUrl (the URL of the Key Vault — this is NOT a secret)
- Include: Jwt:Issuer and Jwt:Audience (not secrets)
- Include: Logging configuration
- Do NOT include: connection strings, passwords, API keys, JWT secrets, or any credential
- Add a JSON comment explaining that secrets come from Key Vault

The app reads DbConnectionString and JwtSecretKey from Key Vault at startup.
```

---

### Prompt A3 — Verify Your Configuration (Copilot Chat)

```
Review this Program.cs and appsettings.json pair for Azure Key Vault configuration.

Check:
1. Is DefaultAzureCredential used (not a client secret)?
2. Is the Key Vault URL read from config, not hardcoded?
3. Are there any remaining hardcoded connection strings or secrets?
4. Is the Key Vault setup gracefully skipped when KeyVaultUrl is empty (for local dev)?
5. Will this work with System-Assigned Managed Identity on Azure App Service?

[PASTE your Program.cs and appsettings.json]
```

---

## Part B: STRIDE Threat Modelling

### Prompt B1 — Generate STRIDE Model for SecureNotes (Copilot Chat)

```
Apply the STRIDE threat model to this API application.

Application: SecureNotes API (ASP.NET Core 8)
Components:
- ASP.NET Core Web API running on Azure App Service
- Azure SQL Database (stores notes, user IDs)
- Azure Key Vault (stores DB connection string and JWT secret)
- Azure AD (issues JWT tokens for authentication)
- GitHub Actions pipeline (deploys the app)
- GitHub repository (source code)

For each STRIDE category, identify ONE specific threat to this application:
- S — Spoofing: [identify one threat]
- T — Tampering: [identify one threat]
- R — Repudiation: [identify one threat]
- I — Information Disclosure: [identify one threat]
- D — Denial of Service: [identify one threat]
- E — Elevation of Privilege: [identify one threat]

For each threat, also state: the attack vector and one mitigation.
```

---

### Prompt B2 — Map AZ-2007 Controls to STRIDE Threats (Copilot Chat)

```
For each STRIDE threat identified for SecureNotes, identify which AZ-2007
security control or Azure service mitigates it.

Use this STRIDE table as input:
[PASTE your completed STRIDE table from Prompt B1 output]

For each threat, map to one or more of:
- Managed Identity (no credentials to steal)
- Azure AD JWT validation (prevents spoofing)
- RBAC least-privilege (limits blast radius)
- Azure Key Vault (credential protection)
- Application Insights + Defender for Cloud (detection)
- Input validation / parameterised queries (prevents injection)
- Ownership check in API (prevents IDOR / elevation of privilege)

Format as a table: Threat | AZ-2007 Control | Azure Service
```

---

## prompt-log.md Template

Copy to `prompt-log.md` and fill in as you go:

| Turn | Prompt (brief) | Result Quality (1–5) | What worked / What to improve |
|------|---------------|---------------------|-------------------------------|
| A1 — Key Vault config | | | |
| A2 — Secure appsettings | | | |
| A3 — Config review | | | |
| B1 — STRIDE model | | | |
| B2 — AZ-2007 mapping | | | |

**STRIDE Table** (fill in from Prompt B1 output):

| Category | Threat | Attack Vector | Mitigation |
|----------|--------|---------------|------------|
| S — Spoofing | | | |
| T — Tampering | | | |
| R — Repudiation | | | |
| I — Info Disclosure | | | |
| D — Denial of Service | | | |
| E — Elevation of Privilege | | | |
