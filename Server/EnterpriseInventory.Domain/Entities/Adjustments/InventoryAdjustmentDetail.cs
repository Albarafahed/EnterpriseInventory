using EnterpriseInventory.Domain.Common;
using EnterpriseInventory.Domain.Entities.Inventory;
using EnterpriseInventory.Domain.Enums;

namespace EnterpriseInventory.Domain.Entities.Adjustments;

public class InventoryAdjustmentDetail
{
    public long InventoryAdjustmentDetailId { get; private set; }
    public long InventoryAdjustmentId { get; private set; }
    public long BatchId { get; private set; }
    public AdjustmentDirection Direction { get; private set; }
    public decimal Quantity { get; private set; }

    public InventoryAdjustment InventoryAdjustment { get; private set; } = null!;
    public Batch Batch { get; private set; } = null!;
    public StockMovement? StockMovement { get; private set; }

    protected InventoryAdjustmentDetail() { }

    internal InventoryAdjustmentDetail(long inventoryAdjustmentId, long batchId, AdjustmentDirection direction, decimal quantity)
    {
        if (batchId <= 0)
            throw new DomainException("الدفعة مطلوبة في تفاصيل التسوية.");
        if (quantity <= 0)
            throw new DomainException("كمية التسوية يجب أن تكون أكبر من الصفر.");

        InventoryAdjustmentId = inventoryAdjustmentId;
        BatchId = batchId;
        Direction = direction;
        Quantity = quantity;
    }
}
