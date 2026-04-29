namespace IngestionWorkerReview.Services;

public interface IDeduplicationCache
{
    bool HasSeen(string sku);
    void MarkSeen(string sku);
}

public class DeduplicationCache : IDeduplicationCache
{
    private readonly HashSet<string> _seen = new();

    public bool HasSeen(string sku) => _seen.Contains(sku);

    public void MarkSeen(string sku) => _seen.Add(sku);
}
