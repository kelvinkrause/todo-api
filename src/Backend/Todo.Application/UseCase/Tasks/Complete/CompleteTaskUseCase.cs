using Todo.Domain.Repositories;
using Todo.Domain.Repositories.Tasks;
using Todo.Exceptions.ExceptionBase;

namespace Todo.Application.UseCase.Tasks.Complete
{
    public class CompleteTaskUseCase : ICompleteTaskUseCase
    {
        private readonly ITaskUpdateOnlyRepository _taskUpdateRepository;
        private readonly IUnitOfWork _unitOfWork;

        public CompleteTaskUseCase(
            ITaskUpdateOnlyRepository taskUpdateRepository, 
            IUnitOfWork unitOfWork)
        {
            _taskUpdateRepository = taskUpdateRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task Execute(Guid id, CancellationToken cancellationToken = default)
        {
            var task = await _taskUpdateRepository.GetByIdWithTrackingAsync(id, cancellationToken)
                ?? throw new NotFoundException($"Task with ID '{id}' not found.");

            if (task.IsCompleted)
                throw new ConflictException($"Task with ID '{id}' is already completed.");
            
            task.Complete();
            
            await _unitOfWork.CommitAsync(cancellationToken);
        }
    }
}
