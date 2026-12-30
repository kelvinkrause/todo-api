using Microsoft.Extensions.DependencyInjection;
using Todo.Application.UseCase.Tasks.Complete;
using Todo.Application.UseCase.Tasks.GetById;
using Todo.Application.UseCase.Tasks.Register;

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
                services.AddScoped<RegisterTaskValidator>();
            }
        }
    }
}
