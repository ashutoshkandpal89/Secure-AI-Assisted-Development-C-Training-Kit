// ============================================================
// NoteSerializer — Starter (Training Version)
//
// GAP 6: Uses BinaryFormatter for serialization.
//        BinaryFormatter is dangerous — it can execute
//        arbitrary code when deserializing untrusted data.
//        It has been removed from .NET 5+ for this reason.
//        This file simulates a legacy utility class that
//        participants discover via Semgrep in Session 5.
//
// TODO Session 5:
// Replace BinaryFormatter with System.Text.Json:
//   var json = JsonSerializer.Serialize(obj);
//   await File.WriteAllTextAsync(path, json);
// ============================================================

#pragma warning disable SYSLIB0011  // BinaryFormatter is obsolete
using System.Runtime.Serialization.Formatters.Binary;
using System.Text.Json;

namespace SecureNotes.Api.Utils;

public static class NoteSerializer
{
    private static readonly string _exportPath =
        Path.Combine(Path.GetTempPath(), "securenotes_export");

    /// <summary>
    /// GAP 6: Uses BinaryFormatter — insecure deserialization risk.
    /// Semgrep will flag this in Session 5 (rule: csharp.lang.security.binaryformatter).
    /// Replace with System.Text.Json before deploying to production.
    /// </summary>
    public static void ExportToFile(object data, string filename)
    {
        Directory.CreateDirectory(_exportPath);
        var path = Path.Combine(_exportPath, filename);

        // GAP 6 IS HERE ↓
#pragma warning disable SYSLIB0011
        using var stream    = File.Open(path, FileMode.Create);
        var       formatter = new BinaryFormatter();
        formatter.Serialize(stream, data);  // <-- BinaryFormatter: never use on untrusted data
#pragma warning restore SYSLIB0011
    }

    /// <summary>
    /// TODO Session 5: This is the secure replacement.
    /// Uncomment this method and delete ExportToFile above.
    /// </summary>
    // public static async Task ExportToFileSecure(object data, string filename)
    // {
    //     Directory.CreateDirectory(_exportPath);
    //     var path = Path.Combine(_exportPath, filename);
    //     var json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
    //     await File.WriteAllTextAsync(path, json);
    // }

    /// <summary>
    /// Safe import using System.Text.Json — use this pattern everywhere.
    /// </summary>
    public static T? ImportFromJson<T>(string json)
    {
        return JsonSerializer.Deserialize<T>(json);
    }
}
#pragma warning restore SYSLIB0011
