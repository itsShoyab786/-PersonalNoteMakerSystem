using FluentValidation;
using Notes.Core.Dtos.RequestDtos;


namespace Notes.Core.FluentValidation
{
    public class UserRegisterValidator : AbstractValidator<RegisterRequest>
    {
        public UserRegisterValidator()
        {
            RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Name is required");

            RuleFor(x => x.Email)
            .NotEmpty()
            .EmailAddress();

            RuleFor(x => x.Password)
            .MinimumLength(6);

        }
    }
}
