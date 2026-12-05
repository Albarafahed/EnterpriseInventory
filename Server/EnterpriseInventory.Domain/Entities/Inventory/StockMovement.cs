using EnterpriseInventory.Domain.Common;
using EnterpriseInventory.Domain.Entities.Adjustments;
using EnterpriseInventory.Domain.Entities.Operations;
using EnterpriseInventory.Domain.Entities.Organization;
using EnterpriseInventory.Domain.Entities.Transfers;
using EnterpriseInventory.Domain.Enums;

namespace EnterpriseInventory.Domain.Entities.Inventory;

public class StockMovement
{
    public long StockMovementId { get; private set; }
    public int WarehouseId { get; private set; }
    public int ItemId { get; private set; }
    public long BatchId { get; private set; }
    public StockMovementType MovementType { get; private set; }
    public decimal Quantity { get; private set; }
    public DateTime EffectiveOccurredAt { get; private set; }
    public DateTime CreatedAt { get; private set; }

    public long? OperationDetailId { get; private set; }
    public long? InventoryTransferDetailId { get; private set; }
    public long? InventoryAdjustmentDetailId { get; private set; }

    public Warehouse Warehouse { get; private set; } = null!;
    public Batch Batch { get; private set; } = null!;
    public OperationDetail? OperationDetail { get; private set; }
    public InventoryTransferDetail? InventoryTransferDetail { get; private set; }
    public InventoryAdjustmentDetail? InventoryAdjustmentDetail { get; private set; }

    protected StockMovement() { }

    private StockMovement(
        int warehouseId,
        int itemId,
        long batchId,
        StockMovementType movementType,
        decimal quantity,
        DateTime effectiveOccurredAt,
        long? operationDetailId,
        long? inventoryTransferDetailId,
        long? inventoryAdjustmentDetailId,
        DateTime? createdAt = null)
    {
        if (warehouseId <= 0 || itemId <= 0 || batchId <= 0)
            throw new DomainException("بيانات المستودع والصنف والدفعة مطلوبة للحركة المخزنية.");
        if (quantity <= 0)
            throw new DomainException("كمية الحركة المخزنية يجب أن تكون أكبر من الصفر.");

        WarehouseId = warehouseId;
        ItemId = itemId;
        BatchId = batchId;
        MovementType = movementType;
        Quantity = quantity;
        EffectiveOccurredAt = effectiveOccurredAt;
        OperationDetailId = operationDetailId;
        InventoryTransferDetailId = inventoryTransferDetailId;
        InventoryAdjustmentDetailId = inventoryAdjustmentDetailId;
        CreatedAt = createdAt ?? DateTime.UtcNow;
    }

    public static StockMovement ForOperationDetail(
        int warehouseId,
        int itemId,
        long batchId,
        OperationType operationType,
        decimal quantity,
        DateTime effectiveOccurredAt,
        long operationDetailId,
        DateTime? createdAt = null)
    {
        if (operationDetailId <= 0)
            throw new DomainException("معرّف تفصيل العملية مطلوب.");

        var movementType = operationType == OperationType.Receipt
            ? StockMovementType.ReceiptIn
            : StockMovementType.IssueOut;

        return new StockMovement(warehouseId, itemId, batchId, movementType, quantity, effectiveOccurredAt, operationDetailId, null, null, createdAt);
    }

    public static StockMovement ForTransferDetail(
        int warehouseId,
        int itemId,
        long batchId,
        StockMovementType movementType,
        decimal quantity,
        DateTime effectiveOccurredAt,
        long transferDetailId,
        DateTime? createdAt = null)
    {
        if (transferDetailId <= 0)
            throw new DomainException("معرّف تفصيل التحويل مطلوب.");
        if (movementType is not (StockMovementType.TransferOut or StockMovementType.TransferIn))
            throw new DomainException("نوع الحركة يجب أن يكون TransferOut أو TransferIn للتحويل.");

        return new StockMovement(warehouseId, itemId, batchId, movementType, quantity, effectiveOccurredAt, null, transferDetailId, null, createdAt);
    }

    public static StockMovement ForAdjustmentDetail(
        int warehouseId,
        int itemId,
        long batchId,
        AdjustmentDirection direction,
        decimal quantity,
        DateTime effectiveOccurredAt,
        long adjustmentDetailId,
        DateTime? createdAt = null)
    {
        if (adjustmentDetailId <= 0)
            throw new DomainException("معرّف تفصيل التسوية مطلوب.");

        var movementType = direction == AdjustmentDirection.Increase
            ? StockMovementType.AdjustmentIn
            : StockMovementType.AdjustmentOut;

        return new StockMovement(warehouseId, itemId, batchId, movementType, quantity, effectiveOccurredAt, null, null, adjustmentDetailId, createdAt);
    }
}
