# Lab 06 — Testing & Security Prompt Reference

---

## Part A: Generate Full Test Suite

### Prompt A1 — Full xUnit Test Suite (Copilot Chat)
Paste this after sharing `NoteValidationService.cs` in Chat:

```
Generate a complete xUnit test class for NoteValidationService.

Class under test: NoteValidationService (no dependencies to mock — pure logic).
Test class name: NoteValidationServiceTest (add to the existing file below the 2 existing tests).
Naming convention: Should_[expected]_When_[condition] — match the existing test names.

Cover ALL 5 public methods with these cases:

ValidateTitle():
  - Valid title (non-empty, max 200) → returns true
  - Null title → returns false
  - Empty string → returns false
  - Whitespace only → returns false
  - Exactly 200 characters → returns true
  - 201 characters → returns false

ValidateBody():
  - Valid body (non-empty, max 2000) → returns true
  - Null body → returns false
  - Empty string → returns false
  - Exactly 2000 characters → returns true
  - 2001 characters → returns false

SanitiseTitle():
  - Normal string → returns trimmed version
  - Leading/trailing whitespace → returns trimmed
  - Null → returns empty string
  - String with HTML tags → returns string with tags stripped

IsOwner():
  - Matching userId and note.UserId → returns true
  - Non-matching → returns false
  - Null userId → returns false
  - Null note → returns false

CalculateSecurityScore():
  - Note with title only → score 0
  - Note with title + body < 1000 chars → score 1
  - Note with body > 1000 chars → score 2
  - Null note → returns 0

Use [Theory] with [InlineData] where testing multiple input values.
Use [Fact] for single-case tests.
Use Assert.True / Assert.False / Assert.Equal / Assert.Throws patterns.
```

---

### Prompt A2 — Parameterised Tests (Copilot Chat)

```
Add [Theory] parameterised tests to NoteValidationServiceTest for:

1. ValidateTitle with [InlineData]:
   Provide at least 6 cases including:
   - (null, false), ("", false), ("  ", false)
   - ("Valid Title", true)
   - (string of 200 chars, true)
   - (string of 201 chars, false)

2. ValidateBody with [InlineData]:
   At least 5 cases covering boundary conditions at 2000 characters.

3. IsOwner with [InlineData]:
   At least 4 cases: matching, non-matching, null userId, empty userId.
```

---

## Part B: OWASP Security Review

### Prompt B1 — Find Vulnerabilities (Copilot Chat)
Paste `UserQueryService.cs` into Chat, then send:

```
Analyse this C# class for OWASP Top 10 (2021) security vulnerabilities.

For each vulnerability found:
1. Line number(s) where the vulnerability exists
2. OWASP category code and name (e.g., A03:2021 - Injection)
3. Severity: Critical / High / Medium / Low
4. Plain-English explanation of why this is dangerous
5. Recommended fix (code snippet if applicable)

Format as a numbered list. Be thorough — this class has at least 6 vulnerabilities.
```

---

### Prompt B2 — Generate Fixed Version (Copilot Chat)

```
Generate a complete fixed version of UserQueryService.cs that remediates
ALL vulnerabilities identified.

Required fixes:
1. SQL Injection: Use parameterised queries with SqlParameter — never string concatenation
2. Hardcoded credentials: Replace with IConfiguration injection using _config["Db:Password"]
3. Broken Access Control: Add [Authorize(Roles = "Admin")] or manual role check before GetAdminData()
4. Insecure Deserialization: Replace BinaryFormatter / ObjectInputStream with System.Text.Json.JsonSerializer
5. Path Traversal: Validate the file path — reject paths containing ".." or absolute paths
6. Sensitive Data Logging: Replace System.Console.WriteLine with ILogger — never log passwords, tokens, or secrets

Show the complete fixed class with all using statements and constructor injection.
```

---

## Part C: SonarQube Report Analysis

### Prompt C1 — Interpret the Report (Copilot Chat)
Open `sonar-report.json`, paste into Chat:

```
This is a SonarQube scan report in JSON format for a C# ASP.NET Core project.

Please:
1. Summarise the quality gate result in 2 sentences
2. List the top 3 most critical issues with: rule ID, file, line, and plain-English explanation
3. For each of the top 3 issues, generate a C# code fix
4. Estimate the total remediation effort in developer-hours
5. Suggest the priority order for fixing all issues (most impactful first)

SonarQube report:
[PASTE contents of sonar-report.json here]
```

---

### Prompt C2 — Auto-Fix Critical Issues (Copilot Chat)

```
Based on this SonarQube report, generate specific C# code fixes for the 3 CRITICAL issues.

For each fix:
- Show the vulnerable code (before)
- Show the fixed code (after)
- Add a comment explaining what the fix does and which OWASP category it addresses

Focus on: SQL injection, hardcoded secrets, and insecure deserialization.
```

---

## prompt-log.md Template

| Turn | Prompt (brief) | Tests Generated | Quality (1–5) | Notes |
|------|---------------|-----------------|---------------|-------|
| A1 — Full test suite | | ? tests | | |
| A2 — Parameterised tests | | ? tests | | |
| B1 — Find vulnerabilities | | N/A | | |
| B2 — Fixed class | | N/A | | |
| C1 — SonarQube analysis | | N/A | | |
| C2 — Auto-fix critical | | N/A | | |

**Test Results (run dotnet test):**
- Tests before Lab 06: ? passing, ? failing
- Tests after Lab 06: ? passing, ? failing (target: all green)

**Vulnerabilities Found:**

| # | OWASP Category | Line | Severity | Fixed? |
|---|---------------|------|----------|--------|
| 1 | | | | ☐ |
| 2 | | | | ☐ |
| 3 | | | | ☐ |
| 4 | | | | ☐ |
| 5 | | | | ☐ |
| 6 | | | | ☐ |
