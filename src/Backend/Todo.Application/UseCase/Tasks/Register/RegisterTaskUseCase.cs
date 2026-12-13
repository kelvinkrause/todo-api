using Todo.Application.Repositories;
using Todo.Application.Repositories.Tasks;
using Todo.Communication.Requests;
using Todo.Communication.Responses;
using Todo.Domain.Entities;
using Todo.Exceptions.ExceptionBase;

namespace Todo.Application.UseCase.Tasks.Register
{
    public class RegisterTaskUseCase : IRegisterTaskUseCase
    {
        private readonly ITaskWriteOnlyRepository _taskWriteOnlyRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly RegisterTaskValidator _validator;
        public RegisterTaskUseCase(
            ITaskWriteOnlyRepository taskWriteOnlyRepository,
            IUnitOfWork unitOfWork,
            RegisterTaskValidator validator)
        {
            _taskWriteOnlyRepository = taskWriteOnlyRepository;
            _unitOfWork = unitOfWork;
            _validator = validator;
        }
        public async Task<ResponseRegisteredTaskJson> Execute(
            RequestRegisterTaskJson request,
            CancellationToken cancellationToken = default)
        {
            await Validate(request, cancellationToken);

            var task = new TaskItem(request.Title, request.Description);

            await _taskWriteOnlyRepository.AddAsync(task, cancellationToken);
            await _unitOfWork.CommitAsync(cancellationToken);

            return new ResponseRegisteredTaskJson
            {
                Id = task.Id,
                Title = task.Title,
                Description = task.Description,
                IsCompleted = task.IsCompleted,
                CreatedAt = task.CreatedAt,
                CompletedAt = task.CompletedAt,
            };
        }

        private async Task Validate(RequestRegisterTaskJson request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                var errorMessages = validationResult.Errors.Select(error => error.ErrorMessage).ToList();

                throw new ErrorOnValidationException(errorMessages);
            }
        }
    }
}
