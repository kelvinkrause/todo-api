using Microsoft.Extensions.DependencyInjection;
using Todo.Application.UseCase.Tasks.Complete;
using Todo.Application.UseCase.Tasks.GetById;
using Todo.Application.UseCase.Tasks.Register;
using Todo.Application.UseCase.Tasks.Reopen;

namespace Todo.Application
{
    public static class DependencyInjectionExtension
    {
        extension(IServiceCollection services)
        {
            public void AddApplication()
            {
                services.AddScoped<IRegisterTaskUseCase, RegisterTaskUseCase>();
                services.AddScoped<IGetTaskByIdUseCase, GetTaskByIdUseCase>();
                services.AddScoped<ICompleteTaskUseCase, CompleteTaskUseCase>();
                services.AddScoped<IReopenTaskUseCase, ReopenTaskUseCase>();
                services.AddScoped<RegisterTaskValidator>();
            }
        }
    }
}
