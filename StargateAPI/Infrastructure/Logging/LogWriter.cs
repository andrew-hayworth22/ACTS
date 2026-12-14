using StargateAPI.Business.Data;

namespace StargateAPI.Infrastructure.Logging
{
    public interface ILogWriter
    {
        Task WriteAsync(Log log);
    }

    public sealed class LogWriter(IServiceScopeFactory scopeFactory, ILogger<LogWriter> logger) : ILogWriter
    {
        public async Task WriteAsync(Log log)
        {
            try
            {
                await using var scope = scopeFactory.CreateAsyncScope();
                var db = scope.ServiceProvider.GetRequiredService<StargateContext>();

                db.Logs.Add(log);
                await db.SaveChangesAsync(CancellationToken.None);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to write log to database for {RequestName}.", log.RequestName);
            }
        }
    }
}
