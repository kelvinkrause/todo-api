using Dapper;
using FluentMigrator.Runner;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Todo.Infrastructure.Migrations
{
    public static class DatabaseMigration
    {
        public static void ExecuteMigrations(
                IServiceProvider serviceProvider,
                IConfiguration configuration)
        {
            EnsureDatabaseCreated(configuration);

            var runner = serviceProvider.GetRequiredService<IMigrationRunner>();

            runner.ListMigrations();

            runner.MigrateUp();
        }

        private static void EnsureDatabaseCreated(IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("DbConnection");

            var connectionStringBuilder = new SqlConnectionStringBuilder(connectionString);

            var databaseName = connectionStringBuilder.InitialCatalog;

            connectionStringBuilder.Remove("Initial Catalog");

            using var connection = new SqlConnection(connectionStringBuilder.ConnectionString);
            
            var parameter = new DynamicParameters();

            parameter.Add("database", databaseName);

            var databaseCount = connection.ExecuteScalar<int>("SELECT COUNT(*) FROM SYS.DATABASES WHERE NAME = @database", parameter);

            if (databaseCount == 0)
            {
                connection.Execute($"CREATE DATABASE [{databaseName}]");
            }
        }
    }
}
