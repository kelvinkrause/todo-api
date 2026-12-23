using Todo.Communication.Responses;

namespace Todo.Application.UseCase.Tasks.GetById
{
    public interface IGetTaskByIdUseCase
    {
        Task<ResponseTaskJson> Execute(Guid id, CancellationToken cancellationToken = default);
    }
}
