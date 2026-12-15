using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace MAX_WIKI_Core.Data;

/// <summary>
/// Периодически выполняет простой запрос, чтобы держать соединения в пуле открытыми.
/// Сервер MySQL (skip_name_resolve=OFF) делает обратный DNS при каждом новом
/// подключении, из-за чего «холодное» соединение может устанавливаться несколько
/// секунд. Keep-alive сглаживает это для пользователей.
/// </summary>
public sealed class DbKeepAliveService : BackgroundService
{
    private static readonly TimeSpan Interval = TimeSpan.FromSeconds(90);

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<DbKeepAliveService> _logger;

    public DbKeepAliveService(IServiceScopeFactory scopeFactory, ILogger<DbKeepAliveService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<WikiDbContext>();
                await db.Database.ExecuteSqlRawAsync("SELECT 1", stoppingToken);
            }
            catch (Exception ex) when (!stoppingToken.IsCancellationRequested)
            {
                _logger.LogWarning(ex, "Keep-alive подключения к MySQL не удался.");
            }

            try
            {
                await Task.Delay(Interval, stoppingToken);
            }
            catch (OperationCanceledException)
            {
                break;
            }
        }
    }
}
