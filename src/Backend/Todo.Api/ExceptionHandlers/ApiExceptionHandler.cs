using Microsoft.AspNetCore.Diagnostics;
using Todo.Communication.Responses;
using Todo.Exceptions.ExceptionBase;

namespace Todo.Api.ExceptionHandlers
{
    public class ApiExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<ApiExceptionHandler> _logger;
        public ApiExceptionHandler(ILogger<ApiExceptionHandler> logger) => _logger = logger;
        public async ValueTask<bool> TryHandleAsync(
            HttpContext httpContext, 
            System.Exception exception, 
            CancellationToken cancellationToken)
        {
            var (statusCode, response) = exception switch
            {
                ErrorOnValidationException validationException => (
                StatusCodes.Status400BadRequest, 
                new ResponseErrorJson { Errors = validationException.GetErrorMessages().ToList() }),
                _ => (
                StatusCodes.Status500InternalServerError,
                new ResponseErrorJson { Errors = ["An unexpected error occurred."] })
            };

            if (statusCode == StatusCodes.Status500InternalServerError)
            {
                _logger.LogError(exception, "Unhandled exception");
            }

            httpContext.Response.StatusCode = statusCode;
            await httpContext.Response.WriteAsJsonAsync(response, cancellationToken);

            return true;
        }
    }
}
