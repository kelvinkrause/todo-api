namespace Todo.Domain.Entities
{
    public class TaskItem
    {
        private string _title = string.Empty;
        private string _description = string.Empty;
        private readonly TimeProvider _timeProvider = TimeProvider.System;
        public Guid Id { get; }
        public string Title
        {
            get => _title;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("O nome não pode ser vazio.", nameof(Title));
                }
                _title = value;
            }
        }
        public string Description
        {
            get => _description;
            set
            {
                _description = value ?? string.Empty;
            }
        }
        public bool IsCompleted => CompletedAt.HasValue;
        public DateTime CreatedAt { get; }
        public DateTime? CompletedAt { get; private set; }

        private TaskItem() { }
        public TaskItem(
            string title,
            string description = "",
            TimeProvider? timeProvider = null)
        {
            _timeProvider = timeProvider ?? TimeProvider.System; // TimeProvider.System é o relogio do sistema.
            
            Id = Guid.NewGuid();
            Title = title;
            Description = description;
            CreatedAt = _timeProvider.GetUtcNow().UtcDateTime; // Armazena a data e hora atual em UTC.
        }
        public string GetTaskInfo()
        {
            return $"""
                Task: {Title}
                Description: {Description}
                Completed: {IsCompleted}
                Completed At: {CompletedAt?.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss") ?? "Not completed"}
                """;
        }

        public void Complete()
        {
            if (IsCompleted)
                throw new InvalidOperationException("A tarefa já foi concluída.");

            CompletedAt = _timeProvider.GetUtcNow().UtcDateTime; // Armazena a data e hora atual em UTC.
        }

        public void Reopen()
        {
            if (!IsCompleted)
                throw new InvalidOperationException("A tarefa não está concluída.");

            CompletedAt = null;
        }
    }
}
