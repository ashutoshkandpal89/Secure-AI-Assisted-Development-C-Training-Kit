// ============================================================
// LAB 04 STARTER: NoteSerializer.cs
// ============================================================
//
// GAP 6: Uses BinaryFormatter — insecure deserialization.
// BinaryFormatter can execute arbitrary code when deserializing
// untrusted data. It is removed from .NET 5+ by design.
//
// Semgrep will flag this with rule:
//   csharp.lang.security.binaryformatter (ERROR severity)
//
// YOUR TASK (Part A):
// 1. Run: semgrep --config=auto src/main/csharp/
// 2. Find this finding in the output
// 3. Use Prompt A1 from prompts.md to generate the fix
// 4. Replace this file's ExportToFile method with the output
// 5. Re-run Semgrep — confirm 0 ERROR findings
// ============================================================

#pragma warning disable SYSLIB0011  // suppresses BinaryFormatter warning — REMOVE after fixing
using System.Runtime.Serialization.Formatters.Binary;
using System.Text.Json;

namespace SecureNotes.Utils;

public static class NoteSerializer
{
    private static readonly string _exportPath =
        Path.Combine(Path.GetTempPath(), "securenotes_export");

    /// <summary>
    /// GAP 6: BinaryFormatter — insecure deserialization.
    ///
    /// Semgrep finding:
    ///   csharp.lang.security.binaryformatter.binaryformatter
    ///   Severity: ERROR
    ///   Line: formatter.Serialize(stream, data)
    ///
    /// Risk: An attacker who can control the input stream can execute
    ///       arbitrary code on the server via a crafted payload.
    ///
    /// Fix: Replace with System.Text.Json.JsonSerializer (see prompts.md Prompt A1)
    /// </summary>
    public static void ExportToFile(object data, string filename)
    {
        Directory.CreateDirectory(_exportPath);
        var path = Path.Combine(_exportPath, filename);

        // ↓ GAP 6 IS HERE — replace this entire block using Prompt A1
#pragma warning disable SYSLIB0011
        using var stream    = File.Open(path, FileMode.Create);
        var       formatter = new BinaryFormatter();
        formatter.Serialize(stream, data);   // DANGEROUS: never use on untrusted data
#pragma warning restore SYSLIB0011
        // ↑ GAP 6 — end of block to replace
    }

    /// <summary>
    /// Safe deserialise using System.Text.Json — this pattern is correct.
    /// Use it as a reference when fixing ExportToFile above.
    /// </summary>
    public static T? ImportFromJson<T>(string json)
    {
        return JsonSerializer.Deserialize<T>(json);
    }
}
#pragma warning restore SYSLIB0011
