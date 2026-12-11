using FluentValidation;
using JustDream.Application.DTOs.AuthenticationProfile;

namespace JustDream.Application.Validators
{
    public class AuthenticationValidator : AbstractValidator<RegisterRequest>
    {
        public AuthenticationValidator()
        {
            RuleFor(x => x.FristName)
                .NotEmpty()
                .MaximumLength(100);
            RuleFor(x => x.SecondName)
                .NotEmpty()
                .MaximumLength(100);

            RuleFor(x => x.Email)
                .NotEmpty()
                .EmailAddress();

            RuleFor(x => x.Password)
                .NotEmpty()
                .MinimumLength(8)
                .Matches("[A-Z]").WithMessage("Password must contain an uppercase letter.")
                .Matches("[0-9]").WithMessage("Password must contain a digit.");

            RuleFor(x => x.Role)
                .Must(r => r is "Founder" or "Investor")
                .WithMessage("Role must be Founder or Investor.");
        }
    }
}
