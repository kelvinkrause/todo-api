namespace Todo.Exceptions.ExceptionBase
{
    public class ErrorOnValidationException : TodoException
    {
        private readonly List<string> _errors;
        public ErrorOnValidationException(List<string> errorsMessages) => _errors = errorsMessages;
        public List<string> GetErrorMessages() => _errors;
    }
}
