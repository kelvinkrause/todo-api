using Todo.Application.Repositories.Tasks;
using Todo.Domain.Entities;

namespace Todo.Infrastructure.DataAccess.Repositories
{
    internal class TaskRepository : ITaskWriteOnlyRepository
    {
        private readonly TodoDbContext _dbContext;
        public TaskRepository(TodoDbContext dbContext) => _dbContext = dbContext;
        public async Task AddAsync(TaskItem taskItem, CancellationToken cancellationToken = default) 
            => await _dbContext.Tasks.AddAsync(taskItem, cancellationToken);
    }
}
