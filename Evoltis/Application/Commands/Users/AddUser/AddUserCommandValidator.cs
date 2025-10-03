using FluentValidation;

namespace Application.Commands.Users.AddUser
{
    public class AddUserCommandValidator : AbstractValidator<AddUserCommand>
    {
        public AddUserCommandValidator()
        {
            RuleFor(v => v.Name)
              .NotEmpty().WithMessage("Name is required.")
              .MaximumLength(100).WithMessage("Name must not exceed 100 characters.");

            RuleFor(v => v.Email)
              .NotEmpty().WithMessage("Email is required.")
              .MaximumLength(100).WithMessage("Email must not exceed 100 characters.");
        }
    }
}
