using Todo.Communication.Requests;
using Todo.Communication.Responses;

namespace Todo.Application.UseCase.Tasks.Register
{
    public interface IRegisterTaskUseCase
    {
        Task<ResponseRegisteredTaskJson> Execute(RequestRegisterTaskJson request, CancellationToken cancellationToken = default);
    }
}
