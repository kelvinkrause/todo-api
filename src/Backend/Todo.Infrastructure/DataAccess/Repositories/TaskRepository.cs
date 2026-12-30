using Microsoft.EntityFrameworkCore;
using Todo.Domain.Entities;
using Todo.Domain.Repositories.Tasks;

namespace Todo.Infrastructure.DataAccess.Repositories
{
    internal class TaskRepository : ITaskWriteOnlyRepository, ITaskReadOnlyRepository, ITaskUpdateOnlyRepository
    {
        private readonly TodoDbContext _dbContext;
        public TaskRepository(TodoDbContext dbContext) => _dbContext = dbContext;
        public async Task AddAsync(TaskItem taskItem, CancellationToken cancellationToken = default) 
            => await _dbContext.Tasks.AddAsync(taskItem, cancellationToken);

        public async Task<TaskItem?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
            => await _dbContext.Tasks
            .AsNoTracking()
            .FirstOrDefaultAsync(task => task.Id.Equals(id), cancellationToken);

        public async Task<TaskItem?> GetByIdWithTrackingAsync(Guid id, CancellationToken cancellationToken = default)
            => await _dbContext.Tasks
            .AsTracking()
            .FirstOrDefaultAsync(task => task.Id.Equals(id), cancellationToken);
    }
}
