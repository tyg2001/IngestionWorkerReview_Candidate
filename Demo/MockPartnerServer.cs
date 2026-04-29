using System.Net;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace IngestionWorkerReview.Demo;

// Demo-only: serves three fake partner manifest payloads so the worker has
// something real to download. NOT in scope for the review.
public class MockPartnerServer : IHostedService
{
    private readonly ILogger<MockPartnerServer> _logger;
    private readonly string _baseUrl;
    private HttpListener? _listener;
    private CancellationTokenSource? _cts;
    private Task? _loop;

    public MockPartnerServer(IConfiguration config, ILogger<MockPartnerServer> logger)
    {
        _logger = logger;
        _baseUrl = config["Demo:PartnerListenUrl"] ?? "http://localhost:5050/";
    }

    public Task StartAsync(CancellationToken cancellationToken)
    {
        _listener = new HttpListener();
        _listener.Prefixes.Add(_baseUrl);
        _listener.Start();
        _logger.LogInformation("MockPartnerServer listening on {Url}", _baseUrl);

        _cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        _loop = Task.Run(() => RunAsync(_cts.Token));
        return Task.CompletedTask;
    }

    private async Task RunAsync(CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            HttpListenerContext ctx;
            try { ctx = await _listener!.GetContextAsync(); }
            catch { return; }

            var path = ctx.Request.Url?.AbsolutePath ?? "/";
            var (body, contentType) = ResolvePayload(path);

            ctx.Response.ContentType = contentType;
            ctx.Response.StatusCode = body is null ? 404 : 200;

            if (body is not null)
            {
                var bytes = Encoding.UTF8.GetBytes(body);
                await ctx.Response.OutputStream.WriteAsync(bytes, ct);
            }

            ctx.Response.Close();
        }
    }

    private static (string? body, string contentType) ResolvePayload(string path) => path switch
    {
        "/manifests/m-001.json" => (
            "[{\"partnerSku\":\"ACME-001\",\"supplierName\":\"Acme Co\",\"quantity\":100,\"priceUsd\":9.99}," +
            "{\"partnerSku\":\"ACME-002\",\"supplierName\":\"Acme Co\",\"quantity\":50,\"priceUsd\":19.99}]",
            "application/json"),
        "/manifests/m-002.json" => (
            "[{\"partnerSku\":\"WIDG-001\",\"supplierName\":\"Widget Inc\",\"quantity\":5,\"priceUsd\":49.99}," +
            "{\"partnerSku\":\"ACME-001\",\"supplierName\":\"Acme Co\",\"quantity\":75,\"priceUsd\":9.99}]",
            "application/json"),
        "/manifests/m-003.ndjson" => (
            "{\"partnerSku\":\"GIZMO-A\",\"supplierName\":\"Gizmo Ltd\",\"quantity\":12,\"priceUsd\":2.50}\n" +
            "{\"partnerSku\":\"GIZMO-B\",\"supplierName\":\"Gizmo Ltd\",\"quantity\":0,\"priceUsd\":2.50}\n",
            "application/x-ndjson"),
        _ => (null, "text/plain")
    };

    public Task StopAsync(CancellationToken cancellationToken)
    {
        _cts?.Cancel();
        try { _listener?.Stop(); } catch { /* listener may already be closed */ }
        return _loop ?? Task.CompletedTask;
    }
}
