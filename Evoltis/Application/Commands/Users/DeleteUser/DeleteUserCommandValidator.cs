using FluentValidation;

namespace Application.Commands.Users.DeleteUser
{
    public class DeleteUserCommandValidator : AbstractValidator<DeleteUserCommand>
    {
        public DeleteUserCommandValidator()
        {
            RuleFor(v => v.Id)
              .NotEmpty().WithMessage("Id is required.");
        }
    }
}
