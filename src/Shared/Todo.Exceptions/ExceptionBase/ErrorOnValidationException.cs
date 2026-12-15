namespace Todo.Exceptions.ExceptionBase
{
    public class ErrorOnValidationException : TodoException
    {
        private readonly List<string> _errors;
        public ErrorOnValidationException(List<string> errorsMessages) : base(string.Join("; ", errorsMessages))
        {
            _errors = errorsMessages;
        }

        public override IList<string> GetErrorMessages() => _errors;
    }
}
