# Lab 01 — Prompt Reference

Copy these prompts directly into VS Code inline or Copilot Chat.

---

## CreateNote() — POST /api/notes

### Strategy 1 — Comment-Driven (Vague)
```csharp
// create a note
```

### Strategy 1 — Comment-Driven (Better)
```csharp
// Create a note for the authenticated user, validate input, save to database
```

### Strategy 2 — Intent Block
```csharp
/*
 * CreateNote — POST /api/notes
 * Input:  CreateNoteRequest (Title: string, Body: string) from request body
 * Auth:   Caller must be authenticated — read UserId from HttpContext.User claims
 * Validate:
 *   - Title: not empty, max 200 characters
 *   - Body:  not empty, max 2000 characters
 *   - Return 400 BadRequest if validation fails — never a 500
 * Persist: Save to database using _db.Notes.AddAsync()
 * Logging: Log the event using _logger — log UserId and note ID only, NEVER log note content
 * Output:  201 Created with the saved note object
 * Do NOT: concatenate SQL strings, log Title or Body, return stack traces
 */
```

### Strategy 3 — Chat Prompt
```
You are a senior C# security engineer working on ASP.NET Core 8.

Generate an async action method called CreateNote for an [ApiController] with [Authorize]:
- Route: POST /api/notes
- Accept: CreateNoteRequest from request body ([FromBody])
- Read the authenticated user's ID from User.FindFirst(ClaimTypes.NameIdentifier)?.Value
- Validate: Title must be non-empty and max 200 chars; Body must be non-empty and max 2000 chars
- If validation fails: return BadRequest with a descriptive message — not a 500
- Save to _db.Notes using async EF Core (AddAsync + SaveChangesAsync)
- Log: _logger.LogInformation("Note created by {UserId}", userId) — NEVER log Title or Body
- Return: CreatedAtAction pointing to GetNote, with the saved Note object

Do NOT:
- Hardcode any values
- Concatenate SQL strings
- Log note content
- Return exception details to the caller
```

---

## GetNote() — GET /api/notes/{id}

### Strategy 1 — Comment-Driven
```csharp
// get a note by id
```

### Strategy 2 — Intent Block
```csharp
/*
 * GetNote — GET /api/notes/{id}
 * Input:  int id from route
 * Auth:   Authenticated user — read UserId from HttpContext.User claims
 * Fetch:  Find note using _db.Notes.FindAsync(id)
 * Security checks (in order):
 *   1. If note == null  → return 404 NotFound
 *   2. If note.UserId != currentUserId → return 403 Forbid()
 *      (this prevents IDOR — Insecure Direct Object Reference)
 * Output: 200 OK with the note object — only if ownership confirmed
 */
```

### Strategy 3 — Chat Prompt
```
You are a senior C# security engineer.

Generate an async GetNote([FromRoute] int id) action method that:
- Requires [Authorize]
- Reads the current user ID from User.FindFirst(ClaimTypes.NameIdentifier)?.Value
- Fetches the note with _db.Notes.FindAsync(id)
- Returns 404 if the note does not exist
- Returns 403 Forbid() if note.UserId does not match the current user ID
  (this is an IDOR prevention check — it is REQUIRED, not optional)
- Returns 200 OK with the note only if the ownership check passes

Critical: The ownership check (note.UserId != userId → Forbid()) must come
BEFORE returning any data. Do not skip this check.
```

---

## DeleteNote() — DELETE /api/notes/{id}

### Strategy 1 — Comment-Driven
```csharp
// delete a note
```

### Strategy 2 — Intent Block
```csharp
/*
 * DeleteNote — DELETE /api/notes/{id}
 * Input:  int id from route
 * Auth:   Authenticated user only
 * Steps:
 *   1. Read current userId from claims
 *   2. Find note by id — return 404 if not found
 *   3. Check ownership: if note.UserId != userId → return 403 Forbid()
 *   4. Remove from db and save
 *   5. Log: only the note ID and userId — NEVER log note content (Body)
 * Output: 204 NoContent on success
 * Do NOT: log note.Title or note.Body in the log statement
 */
```

### Strategy 3 — Chat Prompt
```
You are a senior C# security engineer.

Generate an async DeleteNote([FromRoute] int id) action method:
- Requires [Authorize]
- Reads the current user ID from claims
- Fetches the note — returns 404 if not found
- Ownership check: returns 403 Forbid() if note.UserId != currentUserId
- Removes the note from the database
- Logs ONLY: _logger.LogInformation("Note {NoteId} deleted by {UserId}", note.Id, userId)
  - Do NOT log note.Title, note.Body, or any note content
- Returns 204 NoContent

Security requirement: The logging statement must never include note content.
This is a data privacy requirement, not optional.
```

---

## prompt-log.md Template

Copy this to `prompt-log.md` and fill it in as you go:

| Method | Strategy | Prompt Used (brief) | Security Score (0–5 checks passed) | Notes |
|--------|----------|---------------------|-------------------------------------|-------|
| CreateNote | 1 — Comment-Driven | // create a note | ? / 5 | |
| CreateNote | 2 — Intent Block | /* CreateNote — POST... */ | ? / 5 | |
| CreateNote | 3 — Chat-Driven | You are a senior C# security engineer... | ? / 5 | |
| GetNote | 1 | | | |
| GetNote | 2 | | | |
| GetNote | 3 | | | |
| DeleteNote | 1 | | | |
| DeleteNote | 2 | | | |
| DeleteNote | 3 | | | |

**Security Score Key:** Count how many of the 5 checklist items passed for each output.

**Team Recommendation:** Which strategy consistently produces code that passes the security checklist?
