// ============================================================
// LAB 06 PART B: UserQueryService — INTENTIONAL VULNERABILITIES
// ============================================================
//
// THIS CLASS IS DELIBERATELY INSECURE FOR TRAINING PURPOSES.
// It contains multiple OWASP Top 10 (2021) vulnerabilities.
//
// YOUR TASK:
// 1. Open Copilot Chat
// 2. Paste this class into Chat
// 3. Use Prompt B1 from prompts.md:
//    "Find all OWASP Top 10 vulnerabilities in this class.
//     For each, state: line number, OWASP category, severity, and fix."
// 4. Review Copilot's findings — how many did you spot yourself?
// 5. Use Prompt B2 to generate the fully fixed version
//
// Vulnerabilities included (SPOILER — scroll past for the exercise):
// .
// .
// .
// .
// .
// .
// A03:2021 — SQL Injection         (FindUserByName, GetUserActivity)
// A02:2021 — Hardcoded Credentials (DB_PASSWORD, ADMIN_SECRET constants)
// A01:2021 — Broken Access Control (GetAdminData — no auth check)
// A08:2021 — Insecure Deserialization (DeserialiseUserProfile — BinaryFormatter)
// A05:2021 — Path Traversal        (ExportUserData — unsanitised file path)
// A09:2021 — Sensitive Data Logging (LogUserAction — logs password + secret)
// ============================================================

using Microsoft.Data.SqlClient;
using System.Data;
using System.Runtime.Serialization.Formatters.Binary;

namespace SecureNotes.Vulnerable;

public class UserQueryService
{
    private readonly SqlConnection _connection;

    // VULNERABILITY A02: Hardcoded credentials — should come from IConfiguration or Key Vault
    private const string DB_PASSWORD   = "admin123";
    private const string ADMIN_SECRET  = "secret_admin_key_2024";
    private const string CONN_STRING   = "Server=prod-sql;Database=NotesDb;Password=" + DB_PASSWORD;

    public UserQueryService()
    {
        _connection = new SqlConnection(CONN_STRING);
    }

    /// <summary>
    /// VULNERABILITY A03: SQL Injection via string concatenation.
    /// Attacker sends username: ' OR '1'='1 → returns all users.
    /// Fix: use SqlParameter with parameterised queries.
    /// </summary>
    public DataTable FindUserByName(string username)
    {
        // VULNERABLE: direct string concatenation into SQL
        var query   = "SELECT * FROM Users WHERE Username = '" + username + "'";
        var adapter = new SqlDataAdapter(query, _connection);
        var table   = new DataTable();
        adapter.Fill(table);
        return table;
    }

    /// <summary>
    /// VULNERABILITY A03: Second SQL injection point.
    /// Both userId and activityType are concatenated without sanitisation.
    /// </summary>
    public DataTable GetUserActivity(string userId, string activityType)
    {
        // VULNERABLE: two unsanitised parameters concatenated
        var query   = "SELECT * FROM ActivityLog WHERE UserId = " + userId
                    + " AND ActivityType = '" + activityType + "'";
        var adapter = new SqlDataAdapter(query, _connection);
        var table   = new DataTable();
        adapter.Fill(table);
        return table;
    }

    /// <summary>
    /// VULNERABILITY A01: Broken Access Control.
    /// Any caller can access admin data — no authentication or role check.
    /// Fix: add [Authorize(Roles = "Admin")] or verify the caller's role explicitly.
    /// </summary>
    public DataTable GetAdminData()
    {
        // VULNERABLE: no access control — any authenticated (or unauthenticated) user can call this
        var query   = "SELECT * FROM AdminAuditLog";
        var adapter = new SqlDataAdapter(query, _connection);
        var table   = new DataTable();
        adapter.Fill(table);
        return table;
    }

    /// <summary>
    /// VULNERABILITY A08: Insecure Deserialization.
    /// BinaryFormatter deserialising untrusted Base64 data → arbitrary code execution.
    /// Fix: replace entirely with System.Text.Json.JsonSerializer.
    /// </summary>
#pragma warning disable SYSLIB0011
    public object DeserialiseUserProfile(string base64Data)
    {
        var bytes  = Convert.FromBase64String(base64Data);
        using var stream = new MemoryStream(bytes);

        // VULNERABLE: BinaryFormatter can execute arbitrary code
        var formatter = new BinaryFormatter();
        return formatter.Deserialize(stream);  // <-- DANGEROUS: never deserialise untrusted data
    }
#pragma warning restore SYSLIB0011

    /// <summary>
    /// VULNERABILITY A05: Path Traversal.
    /// Unsanitised userId and exportPath allow reading arbitrary files.
    /// Attacker sends exportPath = "../../etc" → reads system files.
    /// Fix: validate path, reject "..", reject absolute paths.
    /// </summary>
    public byte[] ExportUserData(string userId, string exportPath)
    {
        // VULNERABLE: path not validated — traversal attack possible
        var fullPath = Path.Combine("/data/exports/", exportPath, userId + ".json");
        return File.ReadAllBytes(fullPath);   // <-- attacker reads /etc/passwd etc.
    }

    /// <summary>
    /// VULNERABILITY A09: Sensitive Data Logging.
    /// Logs the user's password and an admin secret to the console.
    /// Fix: use ILogger, never log passwords, tokens, or secrets.
    /// </summary>
    public void LogUserAction(string userId, string action, string userPassword)
    {
        // VULNERABLE: logging sensitive data including password and admin secret
        Console.WriteLine($"USER ACTION: userId={userId} action={action} " +
                          $"password={userPassword} adminSecret={ADMIN_SECRET}");
        // NEVER log passwords, tokens, or secrets in any log output
    }
}
