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
            Exception exception, 
            CancellationToken cancellationToken)
        {
            var (statusCode, response) = exception switch
            {
                ErrorOnValidationException validation => (
                StatusCodes.Status400BadRequest, 
                validation.GetErrorMessages().ToList()),

                NotFoundException notFound => (
                StatusCodes.Status404NotFound,
                notFound.GetErrorMessages().ToList()),

                ConflictException conflict => (
                StatusCodes.Status409Conflict,
                conflict.GetErrorMessages().ToList()),

                _ => (
                StatusCodes.Status500InternalServerError,
                new List<string> { "An unexpected error occurred." })
            };

            if (statusCode == StatusCodes.Status500InternalServerError)
            {
                _logger.LogError(exception, "Unhandled exception");
            }

            httpContext.Response.StatusCode = statusCode;
            await httpContext.Response.WriteAsJsonAsync(new ResponseErrorJson { Errors = response }, cancellationToken);

            return true;
        }
    }
}
