// ============================================================
// LAB 06 PART A: NoteValidationService
// ============================================================
//
// This class has 5 methods with pure business logic (no dependencies).
// No mocking required — perfect for xUnit unit testing.
//
// YOUR TASK:
// 1. Open this file and NoteValidationServiceTest.cs side by side
// 2. Read the 2 existing tests to understand the naming convention
// 3. Open Copilot Chat — use Prompt A1 from prompts.md
// 4. Add the generated tests to NoteValidationServiceTest.cs
// 5. Run: dotnet test — target: 15+ tests, all green
// ============================================================

using System.Text.RegularExpressions;

namespace SecureNotes;

public class NoteValidationService
{
    private const int MaxTitleLength = 200;
    private const int MaxBodyLength  = 2000;

    /// <summary>
    /// Validates that a note title is non-null, non-empty, and within the allowed length.
    /// </summary>
    /// <param name="title">The note title to validate.</param>
    /// <returns>True if the title is valid; false otherwise.</returns>
    public bool ValidateTitle(string? title)
    {
        if (string.IsNullOrWhiteSpace(title)) return false;
        return title.Length <= MaxTitleLength;
    }

    /// <summary>
    /// Validates that a note body is non-null, non-empty, and within the allowed length.
    /// </summary>
    /// <param name="body">The note body to validate.</param>
    /// <returns>True if the body is valid; false otherwise.</returns>
    public bool ValidateBody(string? body)
    {
        if (string.IsNullOrWhiteSpace(body)) return false;
        return body.Length <= MaxBodyLength;
    }

    /// <summary>
    /// Sanitises a title by trimming whitespace and stripping HTML tags.
    /// Returns an empty string if the input is null.
    /// </summary>
    /// <param name="title">The raw title input.</param>
    /// <returns>The sanitised title string.</returns>
    public string SanitiseTitle(string? title)
    {
        if (title == null) return string.Empty;
        var trimmed    = title.Trim();
        var noHtml     = Regex.Replace(trimmed, "<[^>]*>", string.Empty);
        return noHtml;
    }

    /// <summary>
    /// Checks whether the given user ID matches the note's owner.
    /// Returns false if either argument is null.
    /// </summary>
    /// <param name="userId">The ID of the requesting user.</param>
    /// <param name="note">The note to check ownership of.</param>
    /// <returns>True if the user owns the note; false otherwise.</returns>
    public bool IsOwner(string? userId, Note? note)
    {
        if (userId == null || note == null) return false;
        return note.UserId == userId;
    }

    /// <summary>
    /// Calculates a simple security sensitivity score for a note.
    /// Score 0: title only, no body or body &lt;= 1000 chars is score 1, &gt; 1000 chars is score 2.
    /// Returns 0 for null input.
    /// </summary>
    /// <param name="note">The note to score.</param>
    /// <returns>An integer security score: 0, 1, or 2.</returns>
    public int CalculateSecurityScore(Note? note)
    {
        if (note == null) return 0;
        if (string.IsNullOrEmpty(note.Body)) return 0;
        return note.Body.Length > 1000 ? 2 : 1;
    }
}
