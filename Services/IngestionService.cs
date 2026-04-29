using IngestionWorkerReview.Data;
using IngestionWorkerReview.Models;
using IngestionWorkerReview.Queue;
using Microsoft.Extensions.Logging;

namespace IngestionWorkerReview.Services;

public interface IIngestionService
{
    Task ProcessAsync(QueueMessage message);
}

public class IngestionService : IIngestionService
{
    private readonly FileDownloader _downloader;
    private readonly FileParser _parser;
    private readonly IIngestionRepository _repo;
    private readonly IDeduplicationCache _dedupe;
    private readonly ILogger<IngestionService> _logger;

    public IngestionService(
        FileDownloader downloader,
        FileParser parser,
        IIngestionRepository repo,
        IDeduplicationCache dedupe,
        ILogger<IngestionService> logger)
    {
        _downloader = downloader;
        _parser = parser;
        _repo = repo;
        _dedupe = dedupe;
        _logger = logger;
    }

    public async Task ProcessAsync(QueueMessage message)
    {
        _logger.LogInformation(
            "Processing manifest {Manifest} from {Url}",
            message.ManifestId, message.DownloadUrl);

        try
        {
            var json = await _downloader.DownloadAsync(message.DownloadUrl);
            var records = _parser.Parse(json);

            var newRecords = new List<InventoryRecord>();
            foreach (var r in records)
            {
                if (!_dedupe.HasSeen(r.PartnerSku))
                {
                    _dedupe.MarkSeen(r.PartnerSku);
                    newRecords.Add(r);
                }
            }

            await _repo.SaveBatchAsync(newRecords);

            _logger.LogInformation(
                "Saved {Count} new records from manifest {Manifest}. Raw payload: {Payload}",
                newRecords.Count, message.ManifestId, json);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to process manifest {Manifest}", message.ManifestId);
        }
    }
}
