namespace Todo.Application.UseCase.Tasks.Complete
{
    public interface ICompleteTaskUseCase
    {
        Task Execute(Guid id, CancellationToken cancellationToken = default);
    }
}
