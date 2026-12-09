using FluentMigrator;

namespace Todo.Infrastructure.Migrations.Versions
{
    [Migration(DatabaseVersions.TABLE_TASKS, "Create table Tasks")]
    public class Version0000001 : ForwardOnlyMigration
    {
        public override void Up()
        {
            Create.Table("Tasks")
                .WithColumn("Id").AsGuid().PrimaryKey().NotNullable()
                .WithColumn("Title").AsString(255).NotNullable()
                .WithColumn("Description").AsString(int.MaxValue).Nullable()
                .WithColumn("CompletedAt").AsDateTime().Nullable()
                .WithColumn("CreatedAt").AsDateTime().NotNullable();
        }
    }
}
