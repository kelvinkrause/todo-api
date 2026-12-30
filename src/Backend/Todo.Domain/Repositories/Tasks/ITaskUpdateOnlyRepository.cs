using Todo.Domain.Entities;

namespace Todo.Domain.Repositories.Tasks
{
    public interface ITaskUpdateOnlyRepository
    {
        Task<TaskItem?> GetByIdWithTrackingAsync(Guid id, CancellationToken cancellationToken = default);
    }
}
