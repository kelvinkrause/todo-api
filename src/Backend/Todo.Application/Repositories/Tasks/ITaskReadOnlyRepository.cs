using Todo.Domain.Entities;

namespace Todo.Application.Repositories.Tasks
{
    public interface ITaskReadOnlyRepository
    {
        Task<TaskItem?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    }
}
