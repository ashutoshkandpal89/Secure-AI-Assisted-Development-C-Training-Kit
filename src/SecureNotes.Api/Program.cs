// ============================================================
// SecureNotes API — Starter (Training Version)
// WARNING: This file contains INTENTIONAL security gaps.
// Gaps will be fixed progressively across the workshop sessions.
//
// GAP 1: Hardcoded DB connection string in appsettings.json
// GAP 2: Hardcoded JWT secret in appsettings.json
// GAP 5: UseDeveloperExceptionPage leaks stack traces
// ============================================================

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SecureNotes.Api.Data;
using System.Text;
using FluentValidation;
using FluentValidation.AspNetCore;
using SecureNotes.Api.Validators;

var builder = WebApplication.CreateBuilder(args);

// ── KEY VAULT (disabled in starter — added in Session 3 Lab) ──
// TODO Session 3: Uncomment and configure Azure Key Vault
// var kvUrl = builder.Configuration["KeyVaultUrl"];
// if (!string.IsNullOrEmpty(kvUrl))
//     builder.Configuration.AddAzureKeyVault(new Uri(kvUrl), new DefaultAzureCredential());

// ── DATABASE ──────────────────────────────────────────────────
// GAP 1: Connection string is hardcoded in appsettings.json
// TODO Session 3: Move to Azure Key Vault
builder.Services.AddDbContext<NotesDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// ── AUTHENTICATION ────────────────────────────────────────────
// GAP 2: JWT secret is hardcoded in appsettings.json
// TODO Session 3: Move JWT secret to Azure Key Vault
var jwtSecret = builder.Configuration["Jwt:Secret"]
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
            // TODO Session 4: Pin the allowed algorithms
            // ValidAlgorithms = new[] { SecurityAlgorithms.HmacSha256 }
        };
    });

builder.Services.AddAuthorization();

// ── VALIDATION ────────────────────────────────────────────────
// TODO Session 4: Uncomment once FluentValidation validators are created
// builder.Services.AddFluentValidationAutoValidation();
// builder.Services.AddValidatorsFromAssemblyContaining<CreateNoteValidator>();

// ── CONTROLLERS ───────────────────────────────────────────────
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// ── MIDDLEWARE ────────────────────────────────────────────────
// GAP 5: UseDeveloperExceptionPage returns full stack traces to callers
// TODO Session 4: Replace with safe UseExceptionHandler
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// GAP 5 is here — even in non-Development this was previously misconfigured
// The training starts with this ON to demonstrate the risk
app.UseDeveloperExceptionPage();

// TODO Session 4: Replace the above with:
// app.UseExceptionHandler(errApp =>
// {
//     errApp.Run(async ctx =>
//     {
//         ctx.Response.StatusCode  = 500;
//         ctx.Response.ContentType = "application/json";
//         await ctx.Response.WriteAsync("{\"error\":\"An unexpected error occurred.\"}");
//     });
// });

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
