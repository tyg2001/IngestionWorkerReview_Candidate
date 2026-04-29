using IngestionWorkerReview.Data;
using IngestionWorkerReview.Demo;
using IngestionWorkerReview.Queue;
using IngestionWorkerReview.Services;
using IngestionWorkerReview.Workers;
using Microsoft.EntityFrameworkCore;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddDbContext<IngestionDbContext>(opts =>
{
    var conn = builder.Configuration.GetConnectionString("Ingestion");
    if (builder.Environment.IsDevelopment())
        opts.UseSqlite(conn);
    else
        opts.UseSqlServer(conn);
});

if (builder.Environment.IsDevelopment())
{
    builder.Services.AddSingleton<IQueueClient, SeededInMemoryQueueClient>();
    builder.Services.AddHostedService<MockPartnerServer>();
    builder.Services.AddHostedService<DbInitializer>();
}
else
{
    builder.Services.AddSingleton<IQueueClient, InMemoryQueueClient>();
}

builder.Services.AddSingleton<IDeduplicationCache, DeduplicationCache>();

builder.Services.AddSingleton<FileDownloader>();
builder.Services.AddScoped<FileParser>();
builder.Services.AddScoped<IIngestionRepository, IngestionRepository>();
builder.Services.AddScoped<IIngestionService, IngestionService>();

builder.Services.AddHostedService<IngestionWorker>();

// Match production DI behavior in the local dev demo.
builder.ConfigureContainer(new DefaultServiceProviderFactory(new ServiceProviderOptions
{
    ValidateScopes = false,
    ValidateOnBuild = false,
}));

var host = builder.Build();
await host.RunAsync();
