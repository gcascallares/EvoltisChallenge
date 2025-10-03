using FluentValidation;

namespace Application.Commands.Users.UpdateUser
{
    public class UpdateUserCommandValidator : AbstractValidator<UpdateUserCommand>
    {
        public UpdateUserCommandValidator()
        {
            RuleFor(v => v.Name)
              .NotEmpty().WithMessage("Name is required.")
              .MaximumLength(100).WithMessage("Name must not exceed 100 characters.");

            RuleFor(v => v.Email)
              .NotEmpty().WithMessage("Email is required.")
              .MaximumLength(100).WithMessage("Email must not exceed 100 characters.");

            When(v => v.Address != null, () =>
            {
                RuleFor(v => v.Address.Street)
                    .NotEmpty().WithMessage("Street is required.")
                    .MaximumLength(100).WithMessage("Street must not exceed 100 characters.");

                RuleFor(v => v.Address.City)
                    .NotEmpty().WithMessage("City is required.")
                    .MaximumLength(100).WithMessage("City must not exceed 100 characters.");

                RuleFor(v => v.Address.Number)
                    .NotEmpty().WithMessage("Number is required.");

                RuleFor(v => v.Address.State)
                    .NotEmpty().WithMessage("State is required.")
                    .MaximumLength(100).WithMessage("State must not exceed 100 characters.");
            });
        }
    }
}
