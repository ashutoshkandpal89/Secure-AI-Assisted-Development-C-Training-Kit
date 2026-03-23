namespace SecureNotes.Api.Models;

public class Note
{
    public int      Id        { get; set; }
    public string   Title     { get; set; } = string.Empty;
    public string   Body      { get; set; } = string.Empty;
    public string   UserId    { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

// ── Request DTOs ──────────────────────────────────────────────
// GAP 4: No Data Annotation validation attributes here.
// TODO Session 4: After adding FluentValidation, these attributes
// are handled in the validator class instead.

public class CreateNoteRequest
{
    // GAP 4: Missing [Required] and [MaxLength] attributes
    public string Title { get; set; } = string.Empty;
    public string Body  { get; set; } = string.Empty;
}

public class UpdateNoteRequest
{
    public string Title { get; set; } = string.Empty;
    public string Body  { get; set; } = string.Empty;
}
