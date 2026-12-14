using FluentValidation;
using Todo.Communication.Requests;

namespace Todo.Application.UseCase.Tasks.Register
{
    public class RegisterTaskValidator : AbstractValidator<RequestRegisterTaskJson>
    {
        public RegisterTaskValidator()
        {
            RuleFor(task => task.Title).NotEmpty().WithMessage("Title is required.");
            RuleFor(task => task.Description).MaximumLength(2000).WithMessage("Description cannot exceed 2000 characters.");
        }
    }
}
