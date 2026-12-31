namespace Todo.Exceptions.ExceptionBase
{
    public class ConflictException : TodoException
    {
        public ConflictException(string message) : base(message) { }
        public override IList<string> GetErrorMessages() => [Message];
    }
}
