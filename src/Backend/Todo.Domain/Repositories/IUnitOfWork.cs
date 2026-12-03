namespace Todo.Domain.Repositories
{
    internal interface IUnitOfWork
    {
        Task CommitAsync(CancellationToken cancellationToken = default);
    }
}
