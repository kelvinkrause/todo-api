using Todo.Domain.Entities;

namespace Todo.Domain.Repositories.Tasks
{
    public interface ITaskRepository
    {
        Task AddAsync(TaskItem task, CancellationToken cancellationToken = default);
    }
}
