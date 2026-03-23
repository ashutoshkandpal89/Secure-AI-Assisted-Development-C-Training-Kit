// ============================================================
// CreateNoteValidator — TODO for Session 4
//
// This file is intentionally incomplete.
// Participants add the validation rules during Lab 4.
//
// Steps:
//   1. dotnet add package FluentValidation.AspNetCore
//   2. Complete the rules below
//   3. Uncomment registration in Program.cs
// ============================================================

using FluentValidation;
using SecureNotes.Api.Models;

namespace SecureNotes.Api.Validators;

public class CreateNoteValidator : AbstractValidator<CreateNoteRequest>
{
    public CreateNoteValidator()
    {
        // TODO Session 4: Add validation rules here
        //
        // RuleFor(x => x.Title)
        //     .NotEmpty().WithMessage("Title is required")
        //     .MaximumLength(200).WithMessage("Title cannot exceed 200 characters");
        //
        // RuleFor(x => x.Body)
        //     .NotEmpty().WithMessage("Body is required")
        //     .MaximumLength(2000).WithMessage("Body cannot exceed 2000 characters");
    }
}
