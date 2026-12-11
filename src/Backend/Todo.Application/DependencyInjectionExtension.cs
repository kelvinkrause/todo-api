using Microsoft.Extensions.DependencyInjection;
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
                services.AddScoped<RegisterTaskValidator>();
            }
        }
    }
}
