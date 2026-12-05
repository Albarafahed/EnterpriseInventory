using EnterpriseInventory.Domain.Common;
using EnterpriseInventory.Domain.Entities.Organization;

namespace EnterpriseInventory.Domain.Entities.Inventory;

public class StockBalance
{
    public long StockBalanceId { get; private set; }
    public int WarehouseId { get; private set; }
    public int ItemId { get; private set; }
    public long BatchId { get; private set; }
    public decimal Quantity { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    public Warehouse Warehouse { get; private set; } = null!;
    public Batch Batch { get; private set; } = null!;

    protected StockBalance() { }

    public StockBalance(int warehouseId, int itemId, long batchId, decimal initialQuantity = 0, DateTime? utcNow = null)
    {
        if (warehouseId <= 0 || itemId <= 0 || batchId <= 0)
            throw new DomainException("المستودع والصنف والدفعة مطلوبة لإنشاء رصيد المخزون.");
        if (initialQuantity < 0)
            throw new DomainException("رصيد المخزون لا يمكن أن يكون سالباً.");

        WarehouseId = warehouseId;
        ItemId = itemId;
        BatchId = batchId;
        Quantity = initialQuantity;
        UpdatedAt = utcNow ?? DateTime.UtcNow;
    }

    public void Increase(decimal quantity, DateTime utcNow)
    {
        if (quantity <= 0)
            throw new DomainException("الكمية المضافة للرصيد يجب أن تكون أكبر من الصفر.");

        Quantity += quantity;
        UpdatedAt = utcNow;
    }

    public void Decrease(decimal quantity, DateTime utcNow)
    {
        if (quantity <= 0)
            throw new DomainException("الكمية المخصومة من الرصيد يجب أن تكون أكبر من الصفر.");
        if (Quantity < quantity)
            throw new DomainException("الرصيد المتاح في الدفعة لا يكفي للخصم المطلوب.", "INSUFFICIENT_BATCH_BALANCE");

        Quantity -= quantity;
        UpdatedAt = utcNow;
    }
}
