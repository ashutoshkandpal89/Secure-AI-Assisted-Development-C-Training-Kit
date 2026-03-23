// ============================================================
// NotesController Tests — Training Version
//
// Some tests below FAIL intentionally on the starter repo.
// As participants fix each gap, the corresponding test passes.
// Run: dotnet test --verbosity normal to see which pass/fail.
// ============================================================

using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using SecureNotes.Api.Controllers;
using SecureNotes.Api.Data;
using SecureNotes.Api.Models;
using System.Security.Claims;
using Xunit;

namespace SecureNotes.Tests;

public class NotesControllerTests
{
    private NotesDbContext CreateInMemoryDb()
    {
        var options = new DbContextOptionsBuilder<NotesDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new NotesDbContext(options);
    }

    private NotesController CreateController(NotesDbContext db, string userId = "user-A")
    {
        var controller = new NotesController(db, NullLogger<NotesController>.Instance);
        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = new ClaimsPrincipal(new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, userId)
                }, "TestAuth"))
            }
        };
        return controller;
    }

    // ── HEALTH ────────────────────────────────────────────────
    [Fact]
    public async Task Health_Returns200()
    {
        var db         = CreateInMemoryDb();
        var controller = CreateController(db);
        var result     = controller.Health() as OkObjectResult;
        result.Should().NotBeNull();
        result!.StatusCode.Should().Be(200);
    }

    // ── CREATE NOTE ───────────────────────────────────────────
    [Fact]
    public async Task CreateNote_ValidRequest_Returns201()
    {
        var db         = CreateInMemoryDb();
        var controller = CreateController(db, "user-A");
        var request    = new CreateNoteRequest { Title = "Test", Body = "Hello" };

        var result = await controller.CreateNote(request) as CreatedAtActionResult;

        result.Should().NotBeNull();
        result!.StatusCode.Should().Be(201);
    }

    // GAP 4 — This test FAILS on starter repo (no validation)
    // It will PASS after Session 4 when FluentValidation is added
    [Fact]
    public async Task CreateNote_EmptyTitle_Returns400()
    {
        var db         = CreateInMemoryDb();
        var controller = CreateController(db, "user-A");

        // Simulate ModelState failure (FluentValidation sets this)
        controller.ModelState.AddModelError("Title", "Title is required");

        var request = new CreateNoteRequest { Title = "", Body = "Some body" };
        var result  = await controller.CreateNote(request) as BadRequestObjectResult;

        // FAILS on starter — CreateNote doesn't check ModelState
        result.Should().NotBeNull("Expected 400 for empty title");
        result!.StatusCode.Should().Be(400);
    }

    // GAP 4 — This test FAILS on starter repo
    [Fact]
    public async Task CreateNote_BodyTooLong_Returns400()
    {
        var db         = CreateInMemoryDb();
        var controller = CreateController(db, "user-A");

        controller.ModelState.AddModelError("Body", "Body cannot exceed 2000 characters");

        var request = new CreateNoteRequest { Title = "Title", Body = new string('x', 5000) };
        var result  = await controller.CreateNote(request) as BadRequestObjectResult;

        result.Should().NotBeNull("Expected 400 for oversized body");
        result!.StatusCode.Should().Be(400);
    }

    // ── GET NOTE ──────────────────────────────────────────────
    [Fact]
    public async Task GetNote_OwnNote_Returns200()
    {
        var db = CreateInMemoryDb();
        db.Notes.Add(new Note { Id = 1, Title = "Mine", Body = "Body", UserId = "user-A", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow });
        await db.SaveChangesAsync();

        var controller = CreateController(db, "user-A");
        var result     = await controller.GetNote(1) as OkObjectResult;

        result.Should().NotBeNull();
        result!.StatusCode.Should().Be(200);
    }

    // GAP 3 — This test FAILS on starter repo (no ownership check)
    // It will PASS after Session 4 when the Forbid() check is added
    [Fact]
    public async Task GetNote_OtherUsersNote_Returns403()
    {
        var db = CreateInMemoryDb();
        db.Notes.Add(new Note { Id = 2, Title = "Not Mine", Body = "Secret", UserId = "user-B", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow });
        await db.SaveChangesAsync();

        var controller = CreateController(db, "user-A");  // user-A tries to read user-B's note
        var result     = await controller.GetNote(2);

        // FAILS on starter — returns 200 instead of 403
        result.Should().BeOfType<ForbidResult>("user-A must not read user-B's note");
    }

    // ── DELETE NOTE ───────────────────────────────────────────
    [Fact]
    public async Task DeleteNote_OwnNote_Returns204()
    {
        var db = CreateInMemoryDb();
        db.Notes.Add(new Note { Id = 3, Title = "To Delete", Body = "Body", UserId = "user-A", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow });
        await db.SaveChangesAsync();

        var controller = CreateController(db, "user-A");
        var result     = await controller.DeleteNote(3) as NoContentResult;

        result.Should().NotBeNull();
        result!.StatusCode.Should().Be(204);
    }

    [Fact]
    public async Task DeleteNote_OtherUsersNote_Returns403()
    {
        var db = CreateInMemoryDb();
        db.Notes.Add(new Note { Id = 4, Title = "Not Mine", Body = "Body", UserId = "user-B", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow });
        await db.SaveChangesAsync();

        var controller = CreateController(db, "user-A");
        var result     = await controller.DeleteNote(4);

        result.Should().BeOfType<ForbidResult>();
    }
}
