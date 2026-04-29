using IngestionWorkerReview.Queue;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace IngestionWorkerReview.Demo;

// Demo-only: hands out three seeded messages and stops the host once they've
// all been ack'd. NOT in scope for the review.
public class SeededInMemoryQueueClient : IQueueClient
{
    private readonly Queue<QueueMessage> _pending;
    private readonly HashSet<string> _outstanding = new();
    private readonly object _gate = new();
    private readonly IHostApplicationLifetime _lifetime;
    private readonly ILogger<SeededInMemoryQueueClient> _logger;

    public SeededInMemoryQueueClient(
        IConfiguration config,
        IHostApplicationLifetime lifetime,
        ILogger<SeededInMemoryQueueClient> logger)
    {
        _lifetime = lifetime;
        _logger = logger;

        var baseUrl = (config["Demo:PartnerListenUrl"] ?? "http://localhost:5050/").TrimEnd('/');
        _pending = new Queue<QueueMessage>(new[]
        {
            new QueueMessage { ManifestId = "m-001", DownloadUrl = $"{baseUrl}/manifests/m-001.json" },
            new QueueMessage { ManifestId = "m-002", DownloadUrl = $"{baseUrl}/manifests/m-002.json" },
            new QueueMessage { ManifestId = "m-003", DownloadUrl = $"{baseUrl}/manifests/m-003.ndjson" },
        });
    }

    public Task<IReadOnlyList<QueueMessage>> ReceiveBatchAsync(int maxMessages)
    {
        lock (_gate)
        {
            var batch = new List<QueueMessage>();
            while (batch.Count < maxMessages && _pending.Count > 0)
            {
                var msg = _pending.Dequeue();
                _outstanding.Add(msg.ManifestId);
                batch.Add(msg);
            }
            return Task.FromResult<IReadOnlyList<QueueMessage>>(batch);
        }
    }

    public Task AckAsync(QueueMessage message)
    {
        bool drained;
        lock (_gate)
        {
            _outstanding.Remove(message.ManifestId);
            drained = _pending.Count == 0 && _outstanding.Count == 0;
        }
        if (drained)
        {
            _logger.LogInformation("Demo queue drained — stopping host");
            _lifetime.StopApplication();
        }
        return Task.CompletedTask;
    }
}
