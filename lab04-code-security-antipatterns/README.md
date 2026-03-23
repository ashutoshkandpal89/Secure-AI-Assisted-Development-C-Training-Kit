# Lab 04 — Code Security & Anti-Patterns

## Objective
Identify and fix Gap 6 (BinaryFormatter insecure deserialization) using Semgrep,
spot dangerous anti-patterns across C#, Python, and JavaScript, and use Copilot Chat
to review and remediate code — without writing fixes by hand.

## Time
35 minutes (Part A: 15 min | Part B: 20 min)

## Files Provided

| File | Purpose |
|------|---------|
| `src/main/csharp/SecureNotes/Utils/NoteSerializer.cs` | GAP 6 — BinaryFormatter in use |
| `src/main/python/seed_data_vulnerable.py` | Python anti-patterns to review |
| `src/main/javascript/health_ping_vulnerable.js` | JS anti-patterns to review |
| `prompts.md` | Exact Copilot prompts for all parts |
| `semgrep-results.txt` | Pre-run scan output for offline fallback |

## Part A: Semgrep + Fix Gap 6 (15 min)

1. Run Semgrep on the lab folder:
   ```bash
   semgrep --config=auto src/main/csharp/ --output semgrep-results-live.txt
   cat semgrep-results-live.txt
   ```
2. Find the BinaryFormatter finding in the output
3. Open `NoteSerializer.cs` — read the existing BinaryFormatter code
4. Open Copilot Chat — use **Prompt A1** to generate the System.Text.Json replacement
5. Replace the BinaryFormatter code with the generated output
6. Re-run Semgrep — confirm 0 ERROR findings

**What Semgrep should flag:**
- `csharp.lang.security.binaryformatter` — ERROR severity in `NoteSerializer.cs`
- Possibly the hardcoded JWT secret in `appsettings.json` (if not fixed in Lab 02)

## Part B: Anti-Pattern Review (20 min)

### Python Review (8 min)
1. Open `src/main/python/seed_data_vulnerable.py`
2. Spend 3 minutes: how many anti-patterns can you spot yourself?
3. Use **Prompt B1** — paste the file into Copilot Chat
4. Compare Copilot's findings with what you found
5. Use **Prompt B2** to generate the fixed version

**Expected findings:** `pickle.loads`, `shell=True`, `yaml.load` without SafeLoader, `requests.get(verify=False)`, hardcoded credentials

### JavaScript Review (7 min)
1. Open `src/main/javascript/health_ping_vulnerable.js`
2. Use **Prompt B3** to find JS anti-patterns
3. Use **Prompt B4** to generate the fixed version

**Expected findings:** `eval()`, `innerHTML`, `localStorage` for JWT, `verify=False` equivalent

### Group Challenge (5 min)
Your table receives 10 printed code snippets.  
Rank them from safest (1) to most dangerous (10).  
Each table presents their top 3 most dangerous and explains why.

## Expected Output

- `NoteSerializer.cs` using `System.Text.Json` — no BinaryFormatter
- Semgrep re-run shows 0 ERROR findings
- Completed `prompt-log.md` with vulnerability findings from both Python and JS reviews

## Common Mistakes

- **BinaryFormatter #pragma suppress**: remove the `#pragma warning disable SYSLIB0011` after fixing — it was there to silence the warning on the vulnerable code
- **pickle.loads**: the fix is NOT to validate the input — it is to replace pickle with `json.loads` entirely
- **`shell=True`**: always use `shell=False` and pass args as a list — never as a single string with user input
