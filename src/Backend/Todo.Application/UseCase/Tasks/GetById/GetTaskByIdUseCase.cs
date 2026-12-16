using Todo.Application.Repositories.Tasks;
using Todo.Communication.Responses;
using Todo.Exceptions.ExceptionBase;

namespace Todo.Application.UseCase.Tasks.GetById
{
    public class GetTaskByIdUseCase : IGetTaskByIdUseCase
    {
        private readonly ITaskReadOnlyRepository _taskReadOnlyRepository;
        public GetTaskByIdUseCase(ITaskReadOnlyRepository taskReadOnlyRepository)
            => _taskReadOnlyRepository = taskReadOnlyRepository;
        

        public async Task<ResponseTaskJson> Execute(
            Guid id, 
            CancellationToken cancellationToken = default)
        {
            var task = await _taskReadOnlyRepository.GetByIdAsync(id, cancellationToken)
                ?? throw new NotFoundException($"Task with ID '{id}' not found.");

            return new ResponseTaskJson
            {
                Id = task.Id,
                Title = task.Title,
                Description = task.Description,
                IsCompleted = task.IsCompleted,
                CreatedAt = task.CreatedAt,
                CompletedAt = task.CompletedAt
            };
        }
    }
}
