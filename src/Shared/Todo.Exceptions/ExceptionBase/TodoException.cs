namespace Todo.Exceptions.ExceptionBase
{
    public abstract class TodoException : Exception
    {
        protected TodoException(string message) : base(message) { }
        public abstract IList<string> GetErrorMessages();
    }
}
