# Lab 03 — Secure Coding Prompt Reference

---

## Part A: Fix the Three Code Gaps

### Prompt A1 — Fix Gap 3: IDOR Ownership Check (Copilot Chat)

```
You are a senior C# security engineer fixing an IDOR vulnerability.

The GetNote method in an ASP.NET Core 8 Web API controller currently does this:

    var note = await _db.Notes.FindAsync(id);
    if (note == null) return NotFound();
    return Ok(note);  // BUG: No ownership check — any user reads any note

Fix it to:
1. Read the current user's ID: User.FindFirst(ClaimTypes.NameIdentifier)?.Value
2. Find the note with FindAsync(id)
3. Return 404 if note is null
4. Return Forbid() (HTTP 403) if note.UserId != currentUserId
   — This is the IDOR prevention check. It is REQUIRED, not optional.
5. Return Ok(note) ONLY if the ownership check passed

Show only the fixed method body — not the full controller.
```

---

### Prompt A2 — Fix Gap 4: FluentValidation Rules (Copilot Chat)

```
Generate a FluentValidation validator class for CreateNoteRequest in C#.

Requirements:
- Class name: CreateNoteValidator
- Inherits: AbstractValidator<CreateNoteRequest>
- Package / namespace: SecureNotes.Validators
- Rules:
    Title:
      - Must not be empty (NotEmpty)
      - WithMessage: "Title is required"
      - Maximum 200 characters (MaximumLength(200))
      - WithMessage: "Title cannot exceed 200 characters"
    Body:
      - Must not be empty (NotEmpty)
      - WithMessage: "Body is required"
      - Maximum 2000 characters (MaximumLength(2000))
      - WithMessage: "Body cannot exceed 2000 characters"

Also show the two lines to add to Program.cs to register FluentValidation:
  builder.Services.AddFluentValidationAutoValidation();
  builder.Services.AddValidatorsFromAssemblyContaining<CreateNoteValidator>();
```

---

### Prompt A3 — Fix Gap 5: Safe Error Handling (Copilot Chat)

```
Replace the unsafe exception handling in this ASP.NET Core 8 Program.cs.

Current (vulnerable — leaks stack trace):
    app.UseDeveloperExceptionPage();

Generate a replacement using UseExceptionHandler that:
1. Returns HTTP 500 with Content-Type: application/json
2. Returns ONLY: {"error": "An unexpected error occurred."}
3. Does NOT return exception message, stack trace, or any internal details
4. Logs the full exception internally using ILogger (the exception is NOT lost)
5. Can be registered regardless of environment (remove the if IsDevelopment check)

Show the complete UseExceptionHandler block with proper logging.
```

---

## Part B: Secure HTTP Headers

### Prompt B1 — Add Security Headers Middleware (Copilot Chat)

```
Generate ASP.NET Core 8 middleware to add security HTTP response headers.

Add these headers to every response:
1. Strict-Transport-Security: max-age=31536000; includeSubDomains
   (forces HTTPS for 1 year — only add when running on HTTPS)
2. X-Content-Type-Options: nosniff
   (prevents MIME-type sniffing attacks)
3. X-Frame-Options: DENY
   (prevents clickjacking via iframes)
4. Referrer-Policy: no-referrer
   (prevents URL leakage in Referer headers)
5. X-XSS-Protection: 1; mode=block
   (legacy XSS filter for older browsers)

Use app.Use(async (context, next) => { ... }) middleware pattern.
Place it immediately after app.UseHttpsRedirection().
Show only the middleware block — not the full Program.cs.
```

---

### Prompt B2 — JWT Algorithm Pinning (Copilot Chat)

```
Update this ASP.NET Core 8 JWT validation configuration to pin the signing algorithm.

Current TokenValidationParameters does not specify ValidAlgorithms.
Without algorithm pinning, the API is vulnerable to algorithm substitution attacks
(an attacker changes the JWT header to alg:none and bypasses signature validation).

Generate the corrected TokenValidationParameters with:
- All existing checks kept: ValidateIssuer, ValidateAudience, ValidateLifetime, ValidateIssuerSigningKey
- Add: ValidAlgorithms = new[] { SecurityAlgorithms.HmacSha256 }
  (pins to HMAC-SHA256 — rejecting alg:none and other unexpected algorithms)

Show only the TokenValidationParameters block.
```

---

## prompt-log.md Template

| Turn | Prompt (brief) | Result Quality (1–5) | Security gaps fixed? |
|------|---------------|---------------------|----------------------|
| A1 — IDOR fix | | | Gap 3 ☐ |
| A2 — FluentValidation | | | Gap 4 ☐ |
| A3 — Safe error handling | | | Gap 5 ☐ |
| B1 — Security headers | | | |
| B2 — JWT algorithm pin | | | |

**Unit Test Results after Lab 03:**
- `GetNote_OtherUsersNote_Returns403`: ☐ Pass / ☐ Still Failing
- `CreateNote_EmptyTitle_Returns400`: ☐ Pass / ☐ Still Failing
- `CreateNote_BodyTooLong_Returns400`: ☐ Pass / ☐ Still Failing
