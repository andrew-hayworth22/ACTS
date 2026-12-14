using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using StargateAPI.Business.Exceptions;

namespace StargateAPI.Infrastructure
{
    public sealed class GlobalExceptionHandler(IProblemDetailsService problemDetailsService, ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
    {
        private const int SqliteUniqueConstraint = 2067;
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            var (status, title) = exception switch
            {
                NotFoundException => (StatusCodes.Status404NotFound, "Not Found"),
                ConflictException => (StatusCodes.Status409Conflict, "Conflict"),
                ValidationException => (StatusCodes.Status400BadRequest, "Validation Error"),
                BadHttpRequestException e => (e.StatusCode, "Bad Request"),
                DbUpdateException { InnerException: SqliteException { SqliteExtendedErrorCode: SqliteUniqueConstraint } } => (StatusCodes.Status409Conflict, "Conflict"),
                _ => (StatusCodes.Status500InternalServerError, "Internal Server Error")
            };

            var logLevel = status >= 500 ? LogLevel.Error : LogLevel.Warning;

            logger.Log(
                logLevel,
                logLevel == LogLevel.Error ? exception : null,
                "Request {Method} {Path} failed with {StatusCode}: {ExceptionType} {Message}",
                httpContext.Request.Method,
                httpContext.Request.Path,
                status,
                exception.GetType().Name,
                exception.Message
            );

            httpContext.Response.StatusCode = status;

            return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
            {
                HttpContext = httpContext,
                Exception = exception,
                ProblemDetails = new ProblemDetails
                {
                    Status = status,
                    Title = title,
                    Detail = status < 500 ? exception.Message : null
                }
            });
        }
    }
}
