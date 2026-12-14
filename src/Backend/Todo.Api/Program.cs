using Todo.Api.ExceptionHandlers;
using Todo.Application;
using Todo.Infrastructure;
using Todo.Infrastructure.Migrations;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddExceptionHandler<ApiExceptionHandler>();
builder.Services.AddProblemDetails();

builder.Services.AddControllers();

builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddApplication();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    DatabaseMigration.ExecuteMigrations(
        scope.ServiceProvider,
        builder.Configuration);
}

app.UseExceptionHandler();
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();