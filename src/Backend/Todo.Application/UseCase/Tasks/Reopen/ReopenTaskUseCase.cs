using Todo.Domain.Repositories;
using Todo.Domain.Repositories.Tasks;
using Todo.Exceptions.ExceptionBase;

namespace Todo.Application.UseCase.Tasks.Reopen
{
    public class ReopenTaskUseCase : IReopenTaskUseCase
    {
        private readonly ITaskUpdateOnlyRepository _taskUpdateOnlyRepository;
        private readonly IUnitOfWork _unitOfWork;
        public ReopenTaskUseCase(
            ITaskUpdateOnlyRepository taskUpdateOnlyRepository,
            IUnitOfWork unitOfWork)
        {
            _taskUpdateOnlyRepository = taskUpdateOnlyRepository;
            _unitOfWork = unitOfWork;
        }
        public async Task Execute(Guid id, CancellationToken cancellationToken = default)
        {
            var task = await _taskUpdateOnlyRepository.GetByIdWithTrackingAsync(id, cancellationToken)
                ?? throw new NotFoundException($"Task with ID '{id}' not found.");

            if (!task.IsCompleted)
                throw new ConflictException($"Task with ID '{id}' is not completed.");

            task.Reopen();
            
            await _unitOfWork.CommitAsync(cancellationToken);

        }
    }
}
