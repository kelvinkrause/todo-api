using Microsoft.Extensions.Time.Testing;
using Todo.Domain.Entities;

namespace Todo.Tests
{
    public class TaskItemTests
    {
        [Fact]
        public void Complete_TaskCompletes_Successfully()
        {
            var task = new TaskItem("Estudar");

            task.Complete();

            Assert.True(task.IsCompleted);
            Assert.NotNull(task.CompletedAt);

        }

        [Fact]
        public void Complete_TaskAlreadyCompleted_ThrowsInvalidOperationException()
        {
            var task = new TaskItem("Estudar");

            task.Complete();

            Assert.Throws<InvalidOperationException>(() => task.Complete());
        }

        [Fact]
        public void Complete_NewTask_StoresCurrentUtcTime()
        {
            var fakeTime = new FakeTimeProvider(
                new DateTimeOffset(2026, 11, 20, 10, 0, 0, TimeSpan.Zero));

            var task = new TaskItem("Estudar", timeProvider: fakeTime);

            task.Complete();

            Assert.Equal(
                new DateTime(2026, 11, 20, 10, 0, 0, DateTimeKind.Utc),
                task.CompletedAt);

        }

        [Fact]
        public void Complete_AfterReopen_StoresNewCompletionTime()
        {
            var fakeTime = new FakeTimeProvider(
                new DateTimeOffset(2026, 11, 20, 10, 0, 0, TimeSpan.Zero));
            /* 
             * new DateTimeOffset(2026, 11, 20, 10, 0, 0, TimeSpan.Zero) 
             * cria um instante: ano, mês, dia, hora, minuto, segundo e deslocamento do fuso. 
             * TimeSpan.Zero significa “deslocamento zero”, ou seja, UTC. Fica 20/11/2026 às 10:00 UTC.
             */

            var task = new TaskItem("Estudar", timeProvider: fakeTime);

            task.Complete();
            task.Reopen();

            fakeTime.Advance(TimeSpan.FromHours(2));
            // Avança o relógio fake em 2 horas, para 20/11/2026 às 12:00 UTC.

            task.Complete();

            Assert.Equal(
                new DateTime(2026, 11, 20, 12, 0, 0, DateTimeKind.Utc),
                task.CompletedAt);
        }

        [Fact]
        public void Reopen_CompletedTask_ClearsCompletedAt()
        {
            var task = new TaskItem("Estudar");


            task.Complete();

            task.Reopen();

            Assert.False(task.IsCompleted);
            Assert.Null(task.CompletedAt);
        }

        [Fact]
        public void Reopen_TaskNotCompleted_ThrowsInvalidOperationException()
        {
            var task = new TaskItem("Estudar");

            Assert.Throws<InvalidOperationException>(() => task.Reopen());
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData(null)]
        public void Constructor_InvalidTitle_ThrowsArgumentException(string? title)
        {
            Assert.Throws<ArgumentException>(() => new TaskItem(title!));
        }

        [Fact]
        public void Constructor_NullDescription_NormalizesToEmpty()
        {
            var task = new TaskItem("Estudar", null!);

            Assert.Equal(string.Empty, task.Description);
        }

        [Fact]
        public void Title_SetToBlankAfterCreation_ThrowsAndKeepsPreviousTitle()
        {
            var task = new TaskItem("Estudar");

            Assert.Throws<ArgumentException>(() => task.Title = "   ");

            Assert.Equal("Estudar", task.Title);
        }

        [Fact]
        public void Description_SetToNullAfterCreation_NormalizesToEmpty()
        {
            var task = new TaskItem("Estudar", "Descrição inicial");

            task.Description = null!;

            Assert.Equal(string.Empty, task.Description);
        }

        [Fact]
        public void Constructor_NewTask_GeneratesNonEmptyId()
        {
            var task = new TaskItem("Estudar");

            Assert.NotEqual(Guid.Empty, task.Id);
        }

        [Fact]
        public void Constructor_TwoTasks_HaveDifferentIds()
        {
            var first = new TaskItem("Estudar");
            var second = new TaskItem("Estudar");

            Assert.NotEqual(first.Id, second.Id);
        }

        [Fact]
        public void Constructor_NewTask_SetsCreatedAtFromClock()
        {
            var fakeTime = new FakeTimeProvider(
                new DateTimeOffset(2026, 11, 20, 10, 0, 0, TimeSpan.Zero));

            var task = new TaskItem("Estudar", timeProvider: fakeTime);

            Assert.Equal(
                new DateTime(2026, 11, 20, 10, 0, 0, DateTimeKind.Utc),
                task.CreatedAt);
        }
    }
}
