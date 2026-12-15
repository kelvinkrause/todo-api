namespace Todo.Exceptions.ExceptionBase
{
    public class NotFoundException : TodoException
    {
        public NotFoundException(string message) : base(message) { }
        public override IList<string> GetErrorMessages() => [ Message ];
    }
}
