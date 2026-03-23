# Lab 03 — Secure Coding: OWASP, IDOR, Validation & JWT

## Objective
Fix Gaps 3, 4, and 5 in NotesController using Copilot Chat — applying OWASP Top 10
mitigations, ownership enforcement, FluentValidation, and safe error handling.

## Time
30 minutes (Part A: 15 min | Part B: 15 min)

## Files Provided

| File | Purpose |
|------|---------|
| `src/main/csharp/SecureNotes/Controllers/NotesController.cs` | Has GAP 3 (IDOR) and GAP 4 (no validation) |
| `src/main/csharp/SecureNotes/Program.cs` | Has GAP 5 (dev exception page) |
| `src/main/csharp/SecureNotes/Validators/CreateNoteValidator.cs` | Empty stub — complete in Part A |
| `prompts.md` | Exact Copilot prompts for all parts |

## Part A: Fix the Code Gaps (15 min)

### Fix Gap 3 — IDOR in GetNote
1. Open `NotesController.cs` — find `GetNote(int id)`
2. Open Copilot Chat — use **Prompt A1**
3. Add the ownership check exactly as shown in the output
4. Run the unit test: `GetNote_OtherUsersNote_Returns403` — it should now **PASS**

### Fix Gap 4 — No Input Validation
1. Open `Validators/CreateNoteValidator.cs` — it is an empty stub
2. Use **Prompt A2** to generate the FluentValidation rules
3. Uncomment the FluentValidation registration in `Program.cs`
4. Run the unit test: `CreateNote_EmptyTitle_Returns400` — it should now **PASS**

### Fix Gap 5 — Stack Trace in 500 Responses
1. Open `Program.cs` — find `UseDeveloperExceptionPage()`
2. Use **Prompt A3** to generate the safe `UseExceptionHandler` replacement
3. Test: trigger a 500 intentionally — confirm no stack trace in the response body

## Part B: Secure HTTP Headers (15 min)

1. Open Copilot Chat — use **Prompt B1** to generate the secure headers middleware
2. Paste into `Program.cs` after `UseHttpsRedirection()`
3. Deploy or run locally and check headers at `securityheaders.com`

## Expected Output

- `GetNote` has an ownership check — returns 403 for other users' notes
- `CreateNoteValidator` has Title (max 200) and Body (max 2000) rules
- `Program.cs` uses `UseExceptionHandler` — no stack traces to callers
- Secure HTTP headers configured (HSTS, X-Content-Type-Options, X-Frame-Options)
- All 8 unit tests pass

## Common Mistakes

- **Ownership check order**: check `null` FIRST, then check ownership — not the other way round
- **FluentValidation registration**: must uncomment BOTH `AddFluentValidationAutoValidation()` AND `AddValidatorsFromAssemblyContaining<>()` in `Program.cs`
- **UseExceptionHandler must be before UseRouting** — middleware order matters in ASP.NET Core
