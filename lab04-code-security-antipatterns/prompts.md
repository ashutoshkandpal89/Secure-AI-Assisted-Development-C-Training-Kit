# Lab 04 — Anti-Patterns & Semgrep Prompt Reference

---

## Part A: Fix Gap 6 — BinaryFormatter

### Prompt A1 — Replace BinaryFormatter with System.Text.Json (Copilot Chat)

```
You are a senior C# security engineer fixing an insecure deserialization vulnerability.

The current code uses BinaryFormatter which:
- Is marked obsolete and disabled in .NET 5+
- Can execute arbitrary code when deserializing untrusted data
- Is flagged as CRITICAL by Semgrep rule: csharp.lang.security.binaryformatter

Current vulnerable code:
    var formatter = new BinaryFormatter();
    formatter.Serialize(stream, data);

Generate a replacement using System.Text.Json that:
1. Serialises an object to a JSON string: JsonSerializer.Serialize(data)
2. Writes the JSON string to a file asynchronously: File.WriteAllTextAsync(path, json)
3. Includes the using statement: using System.Text.Json;
4. Removes all BinaryFormatter references and #pragma warning disable SYSLIB0011

Also generate a matching safe deserialize method:
    public static T? ImportFromJson<T>(string path)
    - Reads from file: File.ReadAllText(path)
    - Deserialises: JsonSerializer.Deserialize<T>(json)
    - Returns null if file does not exist

Show the complete updated NoteSerializer class.
```

---

### Prompt A2 — Verify Your Fix (Copilot Chat)

```
Review this fixed NoteSerializer.cs class.

Check:
1. Is BinaryFormatter completely removed (including the using statement)?
2. Is #pragma warning disable SYSLIB0011 removed?
3. Does the serialization use System.Text.Json.JsonSerializer?
4. Is the file write async?
5. Does the deserialise method handle null/missing files safely?

[PASTE your fixed NoteSerializer.cs]
```

---

## Part B: Anti-Pattern Reviews

### Prompt B1 — Python OWASP Review (Copilot Chat)
Paste `seed_data_vulnerable.py` into Chat, then send:

```
Analyse this Python script for OWASP Top 10 (2021) security vulnerabilities.

For each vulnerability found:
1. Line number(s)
2. OWASP category code and name (e.g., A08:2021 - Insecure Deserialization)
3. Severity: Critical / High / Medium / Low
4. Plain-English explanation of why it is dangerous
5. One-line fix (code snippet)

Format as a numbered list. This script has at least 5 vulnerabilities.
```

---

### Prompt B2 — Generate Fixed Python Script (Copilot Chat)

```
Generate a complete fixed version of this Python script that remediates ALL vulnerabilities found.

Required fixes:
1. Replace pickle.loads() with json.loads() — same data, zero code execution risk
2. Replace subprocess(cmd, shell=True) with subprocess(cmd_list, shell=False) where cmd_list is a list
3. Replace yaml.load() with yaml.safe_load()
4. Replace requests.get(verify=False) with requests.get(verify=True) — or pass a CA bundle
5. Remove hardcoded credentials — use os.environ.get('VAR_NAME') instead
6. Use Python logging module — not print() — and never log passwords or tokens

Show the complete fixed script with all imports.
```

---

### Prompt B3 — JavaScript OWASP Review (Copilot Chat)
Paste `health_ping_vulnerable.js` into Chat, then send:

```
Analyse this JavaScript/Node.js file for OWASP Top 10 (2021) security vulnerabilities.

For each vulnerability found:
1. Line number(s)
2. OWASP category
3. Severity: Critical / High / Medium / Low
4. Why it is dangerous in one sentence
5. The correct fix

This file has at least 4 vulnerabilities.
```

---

### Prompt B4 — Generate Fixed JavaScript (Copilot Chat)

```
Generate a complete fixed version of this Node.js script that remediates all vulnerabilities.

Required fixes:
1. Replace eval(data) with JSON.parse(data) — never evaluate external input
2. Replace element.innerHTML = userInput with element.textContent = userInput
3. Replace localStorage.setItem('token', jwt) with secure httpOnly cookie usage
   (note: in a Node.js script context, explain why localStorage is never appropriate)
4. Replace any http:// URLs with https://
5. Use proper error handling — never log full error objects that may contain secrets

Show the complete fixed file with all requires/imports.
```

---

## Semgrep Commands Reference

```bash
# Full scan with auto config
semgrep --config=auto src/

# OWASP-specific rules only
semgrep --config=p/owasp-top-ten src/

# Secrets scan
semgrep --config=p/secrets .

# Save output to file
semgrep --config=auto src/ --output semgrep-results.txt

# Re-scan after fixes (confirm 0 ERROR findings)
semgrep --config=auto src/ | grep -E "(ERROR|WARNING|findings)"
```

---

## prompt-log.md Template

| Turn | Prompt (brief) | Findings Count | Severity Levels | What surprised you? |
|------|---------------|----------------|-----------------|---------------------|
| A1 — Fix BinaryFormatter | | N/A | N/A | |
| A2 — Verify fix | | | | |
| B1 — Python review | | | | |
| B2 — Python fix | | N/A | N/A | |
| B3 — JS review | | | | |
| B4 — JS fix | | N/A | N/A | |

**Semgrep Results Before Fixes:**
- Total findings: ___
- ERROR severity: ___
- WARNING severity: ___

**Semgrep Results After Fixes:**
- Total findings: ___
- ERROR severity: ___ (target: 0)
