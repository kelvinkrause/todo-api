using Microsoft.EntityFrameworkCore;
using Todo.Application.Repositories.Tasks;
using Todo.Domain.Entities;

namespace Todo.Infrastructure.DataAccess.Repositories
{
    internal class TaskRepository : ITaskWriteOnlyRepository, ITaskReadOnlyRepository
    {
        private readonly TodoDbContext _dbContext;
        public TaskRepository(TodoDbContext dbContext) => _dbContext = dbContext;
        public async Task AddAsync(TaskItem taskItem, CancellationToken cancellationToken = default) 
            => await _dbContext.Tasks.AddAsync(taskItem, cancellationToken);

        public async Task<TaskItem?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
            => await _dbContext.Tasks
            .AsNoTracking()
            .FirstOrDefaultAsync(task => task.Id.Equals(id), cancellationToken);
    }
}
