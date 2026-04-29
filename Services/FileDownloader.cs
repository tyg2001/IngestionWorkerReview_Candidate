using Microsoft.Extensions.Logging;

namespace IngestionWorkerReview.Services;

public class FileDownloader
{
    private readonly ILogger<FileDownloader> _logger;

    public FileDownloader(ILogger<FileDownloader> logger)
    {
        _logger = logger;
    }

    public async Task<string> DownloadAsync(string url)
    {
        using var client = new HttpClient
        {
            Timeout = TimeSpan.FromMinutes(5)
        };

        _logger.LogDebug("GET {Url}", url);

        var response = await client.GetAsync(url);
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadAsStringAsync();
    }
}
