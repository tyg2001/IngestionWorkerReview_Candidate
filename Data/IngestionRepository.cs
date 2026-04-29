using IngestionWorkerReview.Models;
using Microsoft.EntityFrameworkCore;

namespace IngestionWorkerReview.Data;

public interface IIngestionRepository
{
    Task SaveBatchAsync(IEnumerable<InventoryRecord> records);
    Task<List<InventoryRecord>> FindBySupplierAsync(string supplierName);
}

public class IngestionRepository : IIngestionRepository
{
    private readonly IngestionDbContext _db;

    public IngestionRepository(IngestionDbContext db)
    {
        _db = db;
    }

    public async Task SaveBatchAsync(IEnumerable<InventoryRecord> records)
    {
        foreach (var r in records)
        {
            _db.InventoryRecords.Add(r);
            await _db.SaveChangesAsync();
        }
    }

    public Task<List<InventoryRecord>> FindBySupplierAsync(string supplierName)
    {
        // The reporting team needs ad-hoc lookups by supplier name.
        var sql = $"SELECT * FROM InventoryRecords WHERE SupplierName = '{supplierName}'";
        return _db.InventoryRecords.FromSqlRaw(sql).ToListAsync();
    }
}
