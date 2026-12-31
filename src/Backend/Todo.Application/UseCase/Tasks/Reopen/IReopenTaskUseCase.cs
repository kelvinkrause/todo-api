namespace Todo.Application.UseCase.Tasks.Reopen
{
    public interface IReopenTaskUseCase
    {
        Task Execute(Guid id, CancellationToken cancellationToken = default);
    }
}
