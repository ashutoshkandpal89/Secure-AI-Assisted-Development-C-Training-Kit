// ============================================================
// NotesController — Starter (Training Version)
//
// GAP 3: GetNote has no ownership check (IDOR vulnerability)
//        Any authenticated user can read ANY note by ID.
// GAP 4: CreateNote has no input validation.
//        Any content length and type is accepted.
// ============================================================

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SecureNotes.Api.Data;
using SecureNotes.Api.Models;
using System.Security.Claims;

namespace SecureNotes.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class NotesController : ControllerBase
{
    private readonly NotesDbContext _db;
    private readonly ILogger<NotesController> _logger;

    public NotesController(NotesDbContext db, ILogger<NotesController> logger)
    {
        _db     = db;
        _logger = logger;
    }

    // ── GET /api/notes ────────────────────────────────────────
    // Returns all notes for the currently authenticated user.
    // This endpoint is correctly scoped — no gap here.
    [HttpGet]
    public async Task<IActionResult> GetNotes()
    {
        var userId = GetCurrentUserId();
        var notes  = await _db.Notes
            .Where(n => n.UserId == userId)
            .OrderByDescending(n => n.CreatedAt)
            .ToListAsync();
        return Ok(notes);
    }

    // ── GET /api/notes/{id} ───────────────────────────────────
    // GAP 3: No ownership check.
    // Any authenticated user can retrieve any note by guessing the ID.
    // This is an Insecure Direct Object Reference (IDOR) vulnerability.
    //
    // TODO Session 4:
    // After retrieving the note, add:
    //   var userId = GetCurrentUserId();
    //   if (note.UserId != userId) return Forbid();
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetNote(int id)
    {
        var note = await _db.Notes.FindAsync(id);
        if (note == null) return NotFound();

        // GAP 3 IS HERE — missing ownership check
        // Any authenticated user reaches this line and gets the note
        return Ok(note);
    }

    // ── POST /api/notes ───────────────────────────────────────
    // GAP 4: No input validation.
    // Title and Body are not validated for length, content, or presence.
    //
    // TODO Session 4:
    // 1. Install FluentValidation.AspNetCore
    // 2. Create CreateNoteValidator in Validators/
    // 3. Enable FluentValidation in Program.cs
    [HttpPost]
    public async Task<IActionResult> CreateNote([FromBody] CreateNoteRequest request)
    {
        // GAP 4 IS HERE — no validation at all
        // A client can send an empty title, a 10MB body, or null values

        var userId = GetCurrentUserId();

        var note = new Note
        {
            Title     = request.Title,
            Body      = request.Body,
            UserId    = userId,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _db.Notes.Add(note);
        await _db.SaveChangesAsync();

        _logger.LogInformation("Note created by user {UserId}", userId);
        return CreatedAtAction(nameof(GetNote), new { id = note.Id }, note);
    }

    // ── PUT /api/notes/{id} ───────────────────────────────────
    // Update a note — ownership check IS present here (no gap).
    // Use this as a reference when fixing GetNote in Session 4.
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateNote(int id, [FromBody] UpdateNoteRequest request)
    {
        var userId = GetCurrentUserId();
        var note   = await _db.Notes.FindAsync(id);

        if (note == null)      return NotFound();
        if (note.UserId != userId) return Forbid();   // correct ownership check

        note.Title     = request.Title;
        note.Body      = request.Body;
        note.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        return Ok(note);
    }

    // ── DELETE /api/notes/{id} ────────────────────────────────
    // GAP (adjacent to GAP 4/5): Note body is being logged on delete.
    // This leaks sensitive user content into log files.
    //
    // TODO Session 4:
    // Change log to: _logger.LogInformation("Note {NoteId} deleted by {UserId}", id, userId)
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteNote(int id)
    {
        var userId = GetCurrentUserId();
        var note   = await _db.Notes.FindAsync(id);

        if (note == null)          return NotFound();
        if (note.UserId != userId) return Forbid();

        _db.Notes.Remove(note);
        await _db.SaveChangesAsync();

        // LOGGING GAP: note.Body leaks user content into logs
        _logger.LogInformation(
            "Note deleted. Id: {Id}, Title: {Title}, Body: {Body}",
            note.Id, note.Title, note.Body);  // <-- GAP: never log Body

        return NoContent();
    }

    // ── GET /health ───────────────────────────────────────────
    // Unauthenticated health check — safe for pipeline smoke test.
    [HttpGet("/health")]
    [AllowAnonymous]
    public IActionResult Health() => Ok(new { status = "ok", timestamp = DateTime.UtcNow });

    // ── Helpers ───────────────────────────────────────────────
    private string GetCurrentUserId()
    {
        return User.FindFirst(ClaimTypes.NameIdentifier)?.Value
            ?? User.FindFirst("oid")?.Value
            ?? throw new UnauthorizedAccessException("User ID claim not found in token");
    }
}
