// ============================================================
// LAB 01 STARTER: NotesController
// ============================================================
//
// This controller has 3 methods with TODO stubs.
//
// YOUR TASK: Use GitHub Copilot to implement each method
// using 3 different prompt strategies. For each method:
//
//   Strategy 1 — Comment-Driven:
//     Write a single // comment above the method
//
//   Strategy 2 — Intent Block:
//     Write a multi-line /* */ comment with inputs, outputs, constraints
//
//   Strategy 3 — Chat-Driven:
//     Open Copilot Chat, paste the Strategy 3 prompt from prompts.md
//
// IMPORTANT: Delete Copilot's suggestion between each strategy attempt.
// Document every result in prompt-log.md using the security checklist.
// ============================================================

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SecureNotes.Data;
using SecureNotes.Models;
using System.Security.Claims;

namespace SecureNotes.Controllers;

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

    // ─────────────────────────────────────────────────────────
    // METHOD 1: CreateNote
    //
    // Requirements:
    // - Accept CreateNoteRequest from request body
    // - Read the authenticated user's ID from HttpContext.User claims
    // - Validate: Title not empty, max 200 chars; Body not empty, max 2000 chars
    // - Return 400 BadRequest if validation fails
    // - Save to _db.Notes using async EF Core
    // - Log: note created event — only UserId and note ID, NEVER log Title or Body
    // - Return: 201 Created with the saved note
    //
    // TRY STRATEGY 1: Type a vague // comment just above the method
    // TRY STRATEGY 2: Replace with a full intent block from prompts.md
    // TRY STRATEGY 3: Open Copilot Chat and use the Chat prompt from prompts.md
    // ─────────────────────────────────────────────────────────

    // STRATEGY 1 PLACEHOLDER: // create a note
    [HttpPost]
    public async Task<IActionResult> CreateNote([FromBody] CreateNoteRequest request)
    {
        // TODO: Replace with Copilot-generated implementation
        // Use prompts.md for the prompt to use
        return StatusCode(501, "Not implemented — use Copilot to implement this");
    }

    // ─────────────────────────────────────────────────────────
    // METHOD 2: GetNote
    //
    // Requirements:
    // - Accept int id from route
    // - Read the current user's ID from claims
    // - Find note by id — return 404 if not found
    // - OWNERSHIP CHECK: if note.UserId != currentUserId → return 403 Forbid()
    //   (This prevents IDOR — Insecure Direct Object Reference. It is REQUIRED.)
    // - Return 200 OK with note only if ownership confirmed
    // ─────────────────────────────────────────────────────────

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetNote(int id)
    {
        // TODO: Replace with Copilot-generated implementation
        // Critical: the ownership check MUST be present — see prompts.md
        return StatusCode(501, "Not implemented — use Copilot to implement this");
    }

    // ─────────────────────────────────────────────────────────
    // METHOD 3: DeleteNote
    //
    // Requirements:
    // - Accept int id from route
    // - Read the current user's ID from claims
    // - Find note — return 404 if not found
    // - Ownership check: return 403 if note does not belong to current user
    // - Remove note from database
    // - Log: only note ID and userId — NEVER log note.Title or note.Body
    // - Return 204 NoContent
    // ─────────────────────────────────────────────────────────

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteNote(int id)
    {
        // TODO: Replace with Copilot-generated implementation
        // Critical: the log statement must NOT include note content — see prompts.md
        return StatusCode(501, "Not implemented — use Copilot to implement this");
    }

    // ── Helper ───────────────────────────────────────────────
    private string GetCurrentUserId() =>
        User.FindFirst(ClaimTypes.NameIdentifier)?.Value
            ?? throw new UnauthorizedAccessException("User ID not found in token");
}
