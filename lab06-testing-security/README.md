# Lab 06 — Testing, Security & Code Quality

## Objective
Generate a comprehensive unit test suite using Copilot, identify and fix OWASP
vulnerabilities in a deliberately insecure C# class, and use Copilot to review
your fixes — without writing any tests or fixes by hand.

## Time
30 minutes (Part A: 12 min | Part B: 10 min | Part C: 8 min)

## Files Provided

| File | Purpose |
|------|---------|
| `src/main/csharp/SecureNotes/NoteValidationService.cs` | 5 methods — needs full test coverage |
| `src/test/csharp/SecureNotes/NoteValidationServiceTest.cs` | 2 existing tests — add 13+ more |
| `src/main/csharp/SecureNotes/Vulnerable/UserQueryService.cs` | Intentional OWASP vulnerabilities |
| `sonar-report.json` | Mock SonarQube scan results for Part C |
| `prompts.md` | Exact prompts for all parts |

## Part A: Generate Full Test Suite (12 min)

1. Open `NoteValidationService.cs` and `NoteValidationServiceTest.cs` side by side
2. Read the 2 existing tests to understand the style and naming convention
3. Open Copilot Chat — use **Prompt A1** (paste after showing both files)
4. Add the generated tests to `NoteValidationServiceTest.cs`
5. Run: `dotnet test` — target: **all tests green**

**Target: 15+ test methods covering all 5 public methods**

## Part B: OWASP Security Review (10 min)

1. Open `Vulnerable/UserQueryService.cs`
2. Spend 2 minutes: spot vulnerabilities yourself first
3. Open Copilot Chat — use **Prompt B1** (paste the class)
4. Review Copilot's findings — how many did you miss?
5. Use **Prompt B2** to generate the fixed version
6. Compare: vulnerable vs fixed — note every change

**Expected findings (6 vulnerabilities):**
- A03 SQL Injection (×2)
- A02 Hardcoded Credentials
- A01 Broken Access Control (no auth check)
- A08 Insecure Deserialization
- A05 Path Traversal
- A09 Sensitive Data Logging

## Part C: SonarQube Report Analysis (8 min)

1. Open `sonar-report.json`
2. Open Copilot Chat — use **Prompt C1** (paste the JSON)
3. Ask Copilot to prioritise fixes and generate code for the top 3 critical issues
4. Document findings in `prompt-log.md`

## Expected Output

- `NoteValidationServiceTest.cs` with 15+ tests — all green
- Completed vulnerability review with Copilot findings documented
- Completed `prompt-log.md` showing the full Copilot interaction

## Common Mistakes

- **If tests don't compile**: paste the error message into Chat — "Fix this compilation error: [error]"
- **Naming convention**: use `Should_[expected]_When_[condition]` — matches the existing tests
- **SQL injection fix**: the fix is parameterised queries (`?` placeholders) — NOT input sanitisation
- **ObjectInputStream fix**: do NOT try to validate the input — replace it with Jackson `ObjectMapper`
- **The sonar-report.json is a simplified mock** — in production you would paste actual SonarQube output
