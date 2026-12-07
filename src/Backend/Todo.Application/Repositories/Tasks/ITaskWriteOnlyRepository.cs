using Todo.Domain.Entities;

namespace Todo.Application.Repositories.Tasks
{
    public interface ITaskWriteOnlyRepository
    {
        Task AddAsync(TaskItem taskItem, CancellationToken cancellationToken = default);
    }
}
