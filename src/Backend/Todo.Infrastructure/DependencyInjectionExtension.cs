using FluentMigrator.Runner;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;
using Todo.Domain.Repositories;
using Todo.Domain.Repositories.Tasks;
using Todo.Infrastructure.DataAccess;
using Todo.Infrastructure.DataAccess.Repositories;

namespace Todo.Infrastructure
{
    public static class DependencyInjectionExtension
    {
        extension(IServiceCollection services)
        {
            public void AddInfrastructure(IConfiguration configuration)
            {
                services.AddScoped<ITaskWriteOnlyRepository, TaskRepository>();
                services.AddScoped<ITaskReadOnlyRepository, TaskRepository>();
                services.AddScoped<ITaskUpdateOnlyRepository, TaskRepository>();
                services.AddScoped<IUnitOfWork, UnitOfWork>();

                services.AddDbContext<TodoDbContext>(options =>
                {
                    var connectionString = configuration.GetConnectionString("DbConnection");

                    options.UseSqlServer(connectionString);
                });

                // aqui é onde você configura o FluentMigrator para usar o SQL Server como provedor de banco de dados
                services.AddFluentMigratorCore()
                    .ConfigureRunner(config =>
                    {
                        config.AddSqlServer()
                            .WithGlobalConnectionString(_ =>
                            {
                                var connectionString = configuration.GetConnectionString("DbConnection");
                                return connectionString;
                            })
                            .ScanIn(Assembly.Load("Todo.Infrastructure"))
                            .For.All();
                    });
            }
        }
    }
}
