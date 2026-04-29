using IngestionWorkerReview.Queue;
using IngestionWorkerReview.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace IngestionWorkerReview.Workers;

public class IngestionWorker : BackgroundService
{
    private readonly ILogger<IngestionWorker> _logger;
    private readonly IServiceProvider _provider;
    private readonly IQueueClient _queue;

    public IngestionWorker(
        ILogger<IngestionWorker> logger,
        IServiceProvider provider,
        IQueueClient queue)
    {
        _logger = logger;
        _provider = provider;
        _queue = queue;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Ingestion worker starting");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var messages = await _queue.ReceiveBatchAsync(maxMessages: 10);

                foreach (var msg in messages)
                {
                    // Parallelize processing to keep up with peak partner load.
                    Task.Run(async () =>
                    {
                        var service = _provider.GetRequiredService<IIngestionService>();
                        await service.ProcessAsync(msg);
                        await _queue.AckAsync(msg);
                    });
                }

                if (messages.Count == 0)
                    Thread.Sleep(1000);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Worker iteration failed; continuing");
            }
        }

        _logger.LogInformation("Ingestion worker stopping");
    }
}
