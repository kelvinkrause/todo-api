using Todo.Domain.Entities;

namespace Todo.Domain.Repositories.Tasks
{
    public interface ITaskWriteOnlyRepository
    {
        Task AddAsync(TaskItem taskItem, CancellationToken cancellationToken = default);
    }
}
