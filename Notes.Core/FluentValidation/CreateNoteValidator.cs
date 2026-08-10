using FluentValidation;
using Notes.Core.Dtos.RequestDtos;

namespace Notes.Core.FluentValidation
{
    public class CreateNoteValidator : AbstractValidator<NoteRequest>
    {
        public CreateNoteValidator()
        {
            RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Title is required")
            .MaximumLength(100);

            RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Description is required");
        }
    }
}
