using EnterpriseInventory.Domain.Common;
using EnterpriseInventory.Domain.Entities.Inventory;

namespace EnterpriseInventory.Domain.Entities.Transfers;

public class InventoryTransferDetail
{
    public long InventoryTransferDetailId { get; private set; }
    public long InventoryTransferId { get; private set; }
    public long BatchId { get; private set; }
    public decimal SentQuantity { get; private set; }
    public decimal? ReceivedQuantity { get; private set; }

    public decimal InTransitQuantity => ReceivedQuantity is null ? SentQuantity : 0m;
    public decimal DiscrepancyQuantity => ReceivedQuantity is null ? 0m : SentQuantity - ReceivedQuantity.Value;

    public InventoryTransfer InventoryTransfer { get; private set; } = null!;
    public Batch Batch { get; private set; } = null!;
    public ICollection<StockMovement> StockMovements { get; private set; } = [];

    protected InventoryTransferDetail() { }

    internal InventoryTransferDetail(long inventoryTransferId, long batchId, decimal sentQuantity)
    {
        if (batchId <= 0)
            throw new DomainException("الدفعة مطلوبة في تفاصيل التحويل.");
        if (sentQuantity <= 0)
            throw new DomainException("الكمية المرسلة يجب أن تكون أكبر من الصفر.");

        InventoryTransferId = inventoryTransferId;
        BatchId = batchId;
        SentQuantity = sentQuantity;
    }

    internal void SetReceivedQuantity(decimal receivedQuantity)
    {
        if (receivedQuantity < 0 || receivedQuantity > SentQuantity)
            throw new DomainException("الكمية المستلمة يجب أن تكون بين 0 والكمية المرسلة.");

        ReceivedQuantity = receivedQuantity;
    }
}
