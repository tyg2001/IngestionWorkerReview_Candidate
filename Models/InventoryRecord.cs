namespace IngestionWorkerReview.Models;

public class InventoryRecord
{
    public int Id { get; set; }
    public string PartnerSku { get; set; } = string.Empty;
    public string SupplierName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal PriceUsd { get; set; }
    public DateTime ReceivedAt { get; set; } = DateTime.Now;
}
