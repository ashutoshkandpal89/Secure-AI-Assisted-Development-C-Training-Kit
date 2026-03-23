// ============================================================
// LAB 06 PART A: NoteValidationServiceTest
// ============================================================
//
// 2 tests already exist below.
// YOUR TASK: Add 13+ more tests using Copilot Chat.
//
// Steps:
//   1. Read the 2 existing tests — note the naming convention
//   2. Open Copilot Chat — use Prompt A1 from prompts.md
//   3. Paste the generated tests below the existing ones
//   4. Run: dotnet test — all tests must be green
//
// Target: 15+ test methods total
// Naming: Should_[expected]_When_[condition]
// ============================================================

using Xunit;

namespace SecureNotes;

public class NoteValidationServiceTest
{
    private readonly NoteValidationService _sut = new();

    // ── Existing tests — DO NOT MODIFY ────────────────────────

    [Fact]
    public void Should_ReturnTrue_When_TitleIsValid()
    {
        var result = _sut.ValidateTitle("My Meeting Notes");
        Assert.True(result);
    }

    [Fact]
    public void Should_ReturnFalse_When_TitleIsNull()
    {
        var result = _sut.ValidateTitle(null);
        Assert.False(result);
    }

    // ── ADD YOUR COPILOT-GENERATED TESTS BELOW THIS LINE ──────
    //
    // Use Prompt A1 from prompts.md to generate:
    // - ValidateTitle: 4 more cases (empty, whitespace, 200 chars, 201 chars)
    // - ValidateBody: 5 cases
    // - SanitiseTitle: 4 cases
    // - IsOwner: 4 cases
    // - CalculateSecurityScore: 4 cases

}
