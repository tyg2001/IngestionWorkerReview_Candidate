using System.Text.Json;
using IngestionWorkerReview.Models;

namespace IngestionWorkerReview.Services;

public class FileParser
{
    public List<InventoryRecord> Parse(string json)
    {
        // Partner sometimes sends a JSON array, sometimes NDJSON.
        // Try array first; fall back to per-line.
        try
        {
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            return JsonSerializer.Deserialize<List<InventoryRecord>>(json, options)
                ?? new List<InventoryRecord>();
        }
        catch
        {
            return json.Split('\n')
                .Where(line => !string.IsNullOrWhiteSpace(line))
                .Select(line => JsonSerializer.Deserialize<InventoryRecord>(line)!)
                .ToList();
        }
    }
}
