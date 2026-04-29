using IngestionWorkerReview.Models;
using Microsoft.EntityFrameworkCore;

namespace IngestionWorkerReview.Data;

public class IngestionDbContext : DbContext
{
    public IngestionDbContext(DbContextOptions<IngestionDbContext> options)
        : base(options) { }

    public DbSet<InventoryRecord> InventoryRecords => Set<InventoryRecord>();
}
