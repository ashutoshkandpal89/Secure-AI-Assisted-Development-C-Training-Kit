// ============================================================
// LAB 02 STARTER: Program.cs
// ============================================================
//
// GAP 1 & GAP 2 are in appsettings.json (hardcoded secrets).
//
// YOUR TASK (Part A):
// 1. Use Prompt A1 from prompts.md to generate the Key Vault block
// 2. Paste it at the TODO marker below
// 3. Use Prompt A2 to regenerate appsettings.json without secrets
// ============================================================

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SecureNotes.Data;
using System.Text;
using FluentValidation;
using FluentValidation.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// ── TODO: PASTE KEY VAULT CONFIGURATION HERE ──────────────────
// Use Prompt A1 from prompts.md to generate this block.
// It should:
//   1. Read builder.Configuration["KeyVaultUrl"]
//   2. Skip if empty (for local dev)
//   3. Use DefaultAzureCredential
//   4. Call builder.Configuration.AddAzureKeyVault(...)
// ──────────────────────────────────────────────────────────────

// ── DATABASE ──────────────────────────────────────────────────
// After Lab 02: connection string comes from Key Vault
builder.Services.AddDbContext<NotesDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// ── AUTHENTICATION ────────────────────────────────────────────
// After Lab 02: JWT secret comes from Key Vault
var jwtSecret = builder.Configuration["JwtSecretKey"]
    ?? builder.Configuration["Jwt:Secret"]
    ?? throw new InvalidOperationException("JWT secret not configured");

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer           = true,
            ValidateAudience         = true,
            ValidateLifetime         = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer              = builder.Configuration["Jwt:Issuer"],
            ValidAudience            = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey         = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret)),
        };
    });

builder.Services.AddAuthorization();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();
