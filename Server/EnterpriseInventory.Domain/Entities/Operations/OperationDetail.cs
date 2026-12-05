using EnterpriseInventory.Domain.Common;
using EnterpriseInventory.Domain.Entities.Catalog;
using EnterpriseInventory.Domain.Entities.Inventory;

namespace EnterpriseInventory.Domain.Entities.Operations;

public class OperationDetail
{
    public long OperationDetailId { get; private set; }
    public long StockOperationId { get; private set; }
    public int ItemId { get; private set; }
    public long? BatchId { get; private set; }
    public decimal Quantity { get; private set; }
    public string? ProposedBatchNumber { get; private set; }
    public string? ProposedSupplierBatchNumber { get; private set; }
    public DateOnly? ProposedProductionDate { get; private set; }
    public DateOnly? ProposedExpiryDate { get; private set; }

    public StockOperation StockOperation { get; private set; } = null!;
    public Item Item { get; private set; } = null!;
    public Batch? Batch { get; private set; }
    public StockMovement? StockMovement { get; private set; }

    protected OperationDetail() { }

    internal OperationDetail(
        long stockOperationId,
        int itemId,
        long? batchId,
        decimal quantity,
        string? proposedBatchNumber = null,
        string? proposedSupplierBatchNumber = null,
        DateOnly? proposedProductionDate = null,
        DateOnly? proposedExpiryDate = null)
    {
        if (itemId <= 0)
            throw new DomainException("الصنف مطلوب لتفصيل العملية.");
        if (quantity <= 0)
            throw new DomainException("كمية التفصيل يجب أن تكون أكبر من الصفر.");
        if (batchId is null && string.IsNullOrWhiteSpace(proposedBatchNumber))
            throw new DomainException("يجب تحديد الدفعة أو إدخال رقم دفعة مقترحة.");
        if (proposedExpiryDate is not null && proposedProductionDate is not null && proposedExpiryDate.Value <= proposedProductionDate.Value)
            throw new DomainException("تاريخ انتهاء الصلاحية المقترح يجب أن يكون بعد تاريخ الإنتاج.");

        StockOperationId = stockOperationId;
        ItemId = itemId;
        BatchId = batchId;
        Quantity = quantity;
        ProposedBatchNumber = string.IsNullOrWhiteSpace(proposedBatchNumber) ? null : proposedBatchNumber.Trim();
        ProposedSupplierBatchNumber = string.IsNullOrWhiteSpace(proposedSupplierBatchNumber) ? null : proposedSupplierBatchNumber.Trim();
        ProposedProductionDate = proposedProductionDate;
        ProposedExpiryDate = proposedExpiryDate;
    }

    public void AssignResolvedBatch(long batchId)
    {
        if (batchId <= 0)
            throw new DomainException("معرّف الدفعة غير صالح.");
        BatchId = batchId;
    }
}
