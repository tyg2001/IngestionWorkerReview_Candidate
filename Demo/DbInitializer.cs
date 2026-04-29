using IngestionWorkerReview.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace IngestionWorkerReview.Demo;

// Demo-only: gives the SQLite database a clean schema on each run.
// NOT in scope for the review.
public class DbInitializer : IHostedService
{
    private readonly IServiceProvider _provider;
    private readonly ILogger<DbInitializer> _logger;

    public DbInitializer(IServiceProvider provider, ILogger<DbInitializer> logger)
    {
        _provider = provider;
        _logger = logger;
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        using var scope = _provider.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<IngestionDbContext>();
        await db.Database.EnsureDeletedAsync(cancellationToken);
        await db.Database.EnsureCreatedAsync(cancellationToken);
        _logger.LogInformation("SQLite schema initialised");
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
