using Todo.Application.Repositories;

namespace Todo.Infrastructure.DataAccess
{
    internal class UnitOfWork : IUnitOfWork
    {
        private readonly TodoDbContext _dbContext;
        public UnitOfWork(TodoDbContext dbContext) => _dbContext = dbContext;
        public async Task CommitAsync(CancellationToken cancellationToken = default)
            => await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
