# Lab 01 — Prompt Engineering for Secure C# Code

## Objective
Compare 3 GitHub Copilot prompt strategies on the same C# method stubs.  
Discover how security constraints in prompts directly affect code quality and safety.

## Time
25 minutes

## Setup
1. Open `lab01-prompt-engineering/` in VS Code
2. Confirm GitHub Copilot is active (check bottom status bar)
3. Open `src/main/csharp/SecureNotes/Controllers/NotesController.cs` — your working file
4. Open `prompt-log.md` — fill this in as you go

## The 3 Strategies

| Strategy | How to Use | Best For |
|----------|-----------|----------|
| **1 — Comment-Driven** | Type `//` above the method — one line | Simple, clear tasks |
| **2 — Intent Block** | Write `/* */` multi-line block with inputs, outputs, constraints | Complex or security-sensitive methods |
| **3 — Chat-Driven** | Open Copilot Chat, describe with security constraints in plain English | Anything needing context or role prompting |

## Steps

1. Open `NotesController.cs`
2. Focus on `CreateNote()` first
3. **Try Strategy 1**: Type a vague one-liner above the method and press Tab
4. **Delete** Copilot's suggestion — do not keep it
5. **Try Strategy 2**: Write a detailed intent block (see `prompts.md` for examples)
6. **Delete** again
7. **Try Strategy 3**: Open Copilot Chat, paste Strategy 3 prompt from `prompts.md`
8. Rate each result 1–5 in `prompt-log.md` using the security checklist
9. Repeat for `GetNote()` and `DeleteNote()`
10. **Share your findings** with the group at the end

## Security Checklist (rate each Copilot output)

For each generated method, check:
- [ ] No hardcoded secrets or connection strings
- [ ] Input validated before use (length, nulls, format)
- [ ] No raw SQL string concatenation
- [ ] Ownership checked before data returned (IDOR prevention)
- [ ] Error messages do not expose stack traces

## Key Files

- `src/main/csharp/SecureNotes/Controllers/NotesController.cs` — implement here
- `src/main/csharp/SecureNotes/Models/Note.cs` — data model (read-only)
- `prompts.md` — copy-paste prompts for each strategy
- `prompt-log.md` — document your prompts and results here

## Expected Output

A completed `prompt-log.md` with:
- 9 rated prompt attempts (3 strategies × 3 methods)
- A personal recommendation: which strategy works best for security-sensitive code?

## Common Mistakes

- **Don't keep Copilot's first suggestion** — delete before trying the next strategy
- **Don't just describe WHAT the method is** — describe WHAT IT DOES, its constraints, and what it must NOT do
- **If Copilot gives nothing**: press `Ctrl+Space` or add more security context to the comment
- **Weak prompt = weak output** — the security constraints ARE the prompt quality
