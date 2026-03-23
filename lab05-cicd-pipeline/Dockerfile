# ============================================================
# LAB 05 BONUS: Dockerfile
# ============================================================
#
# This file is EMPTY — use Copilot to generate it.
#
# COPILOT CHAT PROMPT (paste from prompts.md Prompt D1):
# ─────────────────────────────────────────────────────────────
# Generate a production-ready multi-stage Dockerfile for an
# ASP.NET Core 8 application.
#
# Stage 1 — Build:
#   FROM mcr.microsoft.com/dotnet/sdk:8.0 AS builder
#   - Copy .csproj first (layer caching for NuGet restore)
#   - dotnet restore
#   - Copy source
#   - dotnet publish --configuration Release -o /app/publish
#
# Stage 2 — Runtime:
#   FROM mcr.microsoft.com/dotnet/aspnet:8.0
#   - Create non-root user: appuser in appgroup
#   - WORKDIR /app
#   - Copy from builder
#   - Switch to appuser
#   - EXPOSE 8080
#   - HEALTHCHECK: curl --fail http://localhost:8080/health || exit 1
#   - ENTRYPOINT ["dotnet", "SecureNotes.Api.dll"]
# ─────────────────────────────────────────────────────────────
#
# INLINE COMMENT PROMPT (alternative — type above this line):
#   # Multi-stage Dockerfile: Stage 1 builds with dotnet/sdk:8.0,
#   # Stage 2 runs with dotnet/aspnet:8.0. Non-root user. Port 8080.

# TODO: Copilot generates the full Dockerfile here
