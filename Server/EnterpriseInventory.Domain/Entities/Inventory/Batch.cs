using EnterpriseInventory.Domain.Common;
using EnterpriseInventory.Domain.Entities.Adjustments;
using EnterpriseInventory.Domain.Entities.Catalog;
using EnterpriseInventory.Domain.Entities.Operations;
using EnterpriseInventory.Domain.Entities.Stocktakings;
using EnterpriseInventory.Domain.Entities.Transfers;

namespace EnterpriseInventory.Domain.Entities.Inventory;

public class Batch
{
    public long BatchId { get; private set; }
    public int ItemId { get; private set; }
    public string BatchNumber { get; private set; } = null!;
    public string? SupplierBatchNumber { get; private set; }
    public DateOnly? ProductionDate { get; private set; }
    public DateOnly? ExpiryDate { get; private set; }
    public DateTime CreatedAt { get; private set; }

    public Item Item { get; private set; } = null!;

    public ICollection<StockBalance> StockBalances { get; private set; } = [];
    public ICollection<OperationDetail> OperationDetails { get; private set; } = [];
    public ICollection<StockMovement> StockMovements { get; private set; } = [];
    public ICollection<InventoryTransferDetail> TransferDetails { get; private set; } = [];
    public ICollection<StocktakingDetail> StocktakingDetails { get; private set; } = [];
    public ICollection<InventoryAdjustmentDetail> AdjustmentDetails { get; private set; } = [];

    protected Batch() { }

    public Batch(
        int itemId,
        string batchNumber,
        string? supplierBatchNumber = null,
        DateOnly? productionDate = null,
        DateOnly? expiryDate = null,
        DateTime? createdAt = null)
    {
        if (itemId <= 0)
            throw new DomainException("الصنف مطلوب للدفعة.");
        if (string.IsNullOrWhiteSpace(batchNumber))
            throw new DomainException("رقم الدفعة مطلوب.");
        if (expiryDate is not null && productionDate is not null && expiryDate.Value <= productionDate.Value)
            throw new DomainException("تاريخ انتهاء الصلاحية يجب أن يكون بعد تاريخ الإنتاج.");

        ItemId = itemId;
        BatchNumber = batchNumber.Trim();
        SupplierBatchNumber = string.IsNullOrWhiteSpace(supplierBatchNumber) ? null : supplierBatchNumber.Trim();
        ProductionDate = productionDate;
        ExpiryDate = expiryDate;
        CreatedAt = createdAt ?? DateTime.UtcNow;
    }

    public bool IsExpiredAt(DateOnly today)
        => ExpiryDate is not null && ExpiryDate.Value <= today;
}
