namespace IngestionWorkerReview.Queue;

public class QueueMessage
{
    public string ManifestId { get; set; } = string.Empty;
    public string DownloadUrl { get; set; } = string.Empty;
}

public interface IQueueClient
{
    Task<IReadOnlyList<QueueMessage>> ReceiveBatchAsync(int maxMessages);
    Task AckAsync(QueueMessage message);
}

// Stand-in for the real partner queue client (Service Bus / SQS).
// Not in scope for review.
public class InMemoryQueueClient : IQueueClient
{
    public Task<IReadOnlyList<QueueMessage>> ReceiveBatchAsync(int maxMessages)
        => Task.FromResult<IReadOnlyList<QueueMessage>>(Array.Empty<QueueMessage>());

    public Task AckAsync(QueueMessage message) => Task.CompletedTask;
}
