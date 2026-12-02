using Todo.Communication.Requests;
using Todo.Communication.Responses;

namespace Todo.Application.UseCase.Tasks.Register
{
    public class RegisterTaskUseCase : IRegisterTaskUseCase
    {
        public Task<ResponseRegisteredTaskJson> Execute(RequestRegisterTaskJson request)
        {
            throw new NotImplementedException();
        }
    }
}
