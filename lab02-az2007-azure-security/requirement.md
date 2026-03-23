# Lab 02 — Azure Resource Requirements

## Resources to Provision

Run these Azure CLI commands **in order** before or during Part A.

---

## Step 1 — Resource Group (if not already created)

```bash
az group create \
  --name rg-securenotes \
  --location eastus
```

---

## Step 2 — Azure Key Vault

```bash
az keyvault create \
  --name kv-securenotes-[YOURNAME] \
  --resource-group rg-securenotes \
  --location eastus \
  --sku Standard
```

Replace `[YOURNAME]` with your name — Key Vault names must be globally unique.

---

## Step 3 — Add Secrets to Key Vault

```bash
# Gap 1 fix: DB connection string → Key Vault
az keyvault secret set \
  --vault-name kv-securenotes-[YOURNAME] \
  --name DbConnectionString \
  --value "Server=localhost;Database=SecureNotesDb;Trusted_Connection=True;TrustServerCertificate=True"

# Gap 2 fix: JWT secret → Key Vault
az keyvault secret set \
  --vault-name kv-securenotes-[YOURNAME] \
  --name JwtSecretKey \
  --value "$(openssl rand -base64 32)"
```

---

## Step 4 — Azure App Service (needed later for Lab 05)

```bash
# Create App Service Plan (free tier)
az appservice plan create \
  --name asp-securenotes \
  --resource-group rg-securenotes \
  --sku F1 \
  --is-linux

# Create Web App
az webapp create \
  --name securenotes-[YOURNAME] \
  --resource-group rg-securenotes \
  --plan asp-securenotes \
  --runtime "DOTNETCORE:8.0"
```

---

## Step 5 — Enable Managed Identity on App Service

```bash
az webapp identity assign \
  --name securenotes-[YOURNAME] \
  --resource-group rg-securenotes
```

**Copy the `principalId` from the output — you need it in Step 6.**

---

## Step 6 — Grant App Service Access to Key Vault

```bash
az keyvault set-policy \
  --name kv-securenotes-[YOURNAME] \
  --object-id [PRINCIPAL-ID-FROM-STEP-5] \
  --secret-permissions get list

# Or using RBAC role assignment (preferred):
az role assignment create \
  --role "Key Vault Secrets User" \
  --assignee [PRINCIPAL-ID-FROM-STEP-5] \
  --scope $(az keyvault show --name kv-securenotes-[YOURNAME] --query id -o tsv)
```

---

## Verify Setup

```bash
# Confirm secrets exist
az keyvault secret list --vault-name kv-securenotes-[YOURNAME] --query "[].name"

# Confirm Managed Identity is assigned
az webapp identity show \
  --name securenotes-[YOURNAME] \
  --resource-group rg-securenotes
```

---

## What Goes Into appsettings.json After This Lab

```json
{
  "KeyVaultUrl": "https://kv-securenotes-[YOURNAME].vault.azure.net/",
  "Jwt": {
    "Issuer":   "SecureNotes",
    "Audience": "SecureNotesUsers"
  },
  "Logging": {
    "LogLevel": { "Default": "Information" }
  }
}
```

**No connection strings. No secrets. No passwords. Ever.**
