using MediatR;
using StargateAPI.Business.Data;
using StargateAPI.Business.Exceptions;
using System.Diagnostics;

namespace StargateAPI.Infrastructure.Logging
{
    public sealed class LoggingBehavior<TRequest, TResponse>(ILogWriter writer)
        : IPipelineBehavior<TRequest, TResponse> where TRequest : notnull
    {
        public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
        {
            var requestName = typeof(TRequest).Name;
            var start = Stopwatch.GetTimestamp();

            try
            {
                var response = await next();
                await writer.WriteAsync(Log(LogLevel.Information, requestName, "Succeeded", start));
                return response;
            }
            catch (Exception ex)
            {
                var level = ex switch
                {
                    NotFoundException or ConflictException or ValidationException => LogLevel.Warning,
                    OperationCanceledException => LogLevel.Information,
                    _ => LogLevel.Error,
                };
                var log = Log(level, requestName, ex.Message, start);
                if (level == LogLevel.Error)
                {
                    log.Exception = ex.ToString();
                }

                await writer.WriteAsync(log);
                throw;
            }
        }

        private static Log Log(LogLevel level, string requestName, string message, long start) => new()
        {
            TimestampUtc = DateTime.UtcNow,
            Level = level,
            RequestName = requestName,
            Message = message,
            DurationMs = Stopwatch.GetElapsedTime(start).TotalMilliseconds,
            TraceId = Activity.Current?.Id,
        };
    }
}
