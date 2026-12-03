using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Diagnostics.Metrics;
using Todo.Domain.Entities;

namespace Todo.Infrastructure.DataAccess.Configurations
{
    internal class TaskItemConfiguration : IEntityTypeConfiguration<TaskItem>
    {
        public void Configure(EntityTypeBuilder<TaskItem> builder)
        {
            builder.ToTable("Tasks");

            //HasKey(t => t.Id): diz que o Id é a chave primária. Ao nomear a propriedade, o EF passa a mapeá-la mesmo sem setter, usando o campo escondido que o compilador cria.
            builder.HasKey(t => t.Id);
            builder.Property(t => t.Id).ValueGeneratedNever();
            
            builder.Property(t => t.CreatedAt);
        }
    }
}
