# Partner Inventory Ingestion Worker — Code Review Exercise

You're reviewing a PR from a **senior dev** on the team who's been working
under a **Friday deadline** to onboard a new partner inventory feed.

Time: ~45 minutes total. Spend the first 30 reviewing, then we'll discuss.

## What this PR does

Adds a background worker that consumes manifest messages from the partner
queue, downloads each inventory snapshot, deduplicates against records we've
already processed, and writes the new ones to SQL.

## Context you should assume

- **Runtime:** .NET 8, deployed as a Linux container behind Kubernetes.
- **Scale:** ~50k messages/day today; expected to grow 10x next quarter and
  scale out to multiple worker instances.
- **Files:** 1 KB to 50 MB of JSON per manifest.
- **DB:** SQL Server in production (EF Core 8). Local dev uses SQLite via
  the override in `appsettings.Development.json`.
- **Partner data:** inventory records — SKUs, quantities, prices. Not strictly
  PII, but **partner contracts forbid storing the raw payload anywhere
  outside the database.**
- **Deployment:** secrets normally come from Azure Key Vault in prod; the
  team uses `dotnet user-secrets` locally.

## What's in this PR (in scope)

| File | Purpose |
| ---- | ------- |
| `Program.cs` | Host setup and DI |
| `Workers/IngestionWorker.cs` | `BackgroundService` polling the queue |
| `Services/IngestionService.cs` | Download → parse → dedupe → save |
| `Services/FileDownloader.cs` | HTTP fetch |
| `Services/FileParser.cs` | JSON / NDJSON |
| `Services/DeduplicationCache.cs` | In-memory SKU dedup |
| `Data/IngestionRepository.cs` | EF write + ad-hoc supplier lookup |
| `Data/IngestionDbContext.cs` | DbContext |
| `Models/InventoryRecord.cs` | Entity |
| `Queue/IQueueClient.cs` | Queue interface (the `InMemoryQueueClient` stub is *not* in scope) |
| `appsettings.json` | Production config |

## Out of scope

The `Demo/` folder and `appsettings.Development.json` exist only so the
worker can be run locally end-to-end. **Don't review them** — they're
test-harness scaffolding for the interviewer.

## Running it locally (optional)

```
cd IngestionWorkerReview
dotnet run
```

Spins up an in-process mock partner server on `http://localhost:5050/`,
seeds three messages, processes them, and shuts down.

## What we're looking for

Review like you would a real PR — with the author in the room.

- Block what should block.
- Suggest what should be suggested.
- Call out judgment calls as judgment calls.
- Skip what isn't worth flagging.

We care more about **what you catch and how you communicate it** than about
covering every line. Talk through your priorities — assume the author needs
to ship this week and that you have to help them get there safely.
