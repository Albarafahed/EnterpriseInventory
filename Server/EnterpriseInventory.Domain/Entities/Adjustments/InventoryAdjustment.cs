using EnterpriseInventory.Domain.Common;
using EnterpriseInventory.Domain.Entities.Identity;
using EnterpriseInventory.Domain.Entities.Organization;
using EnterpriseInventory.Domain.Entities.Stocktakings;
using EnterpriseInventory.Domain.Entities.Transfers;
using EnterpriseInventory.Domain.Enums;

namespace EnterpriseInventory.Domain.Entities.Adjustments;

public class InventoryAdjustment
{
    private readonly List<InventoryAdjustmentDetail> _details = [];

    public long InventoryAdjustmentId { get; private set; }
    public int WarehouseId { get; private set; }
    public long? StocktakingId { get; private set; }
    public long? InventoryTransferId { get; private set; }
    public int CreatedByUserId { get; private set; }
    public int? ApprovedByUserId { get; private set; }
    public InventoryAdjustmentStatus Status { get; private set; }
    public InventoryAdjustmentType AdjustmentType { get; private set; }
    public string Reason { get; private set; } = null!;
    public DateTime SubmittedAt { get; private set; }
    public DateTime? ApprovedAt { get; private set; }
    public byte[] RowVersion { get; private set; } = null!;

    public Warehouse Warehouse { get; private set; } = null!;
    public Stocktaking? Stocktaking { get; private set; }
    public InventoryTransfer? InventoryTransfer { get; private set; }
    public User CreatedByUser { get; private set; } = null!;
    public User? ApprovedByUser { get; private set; }

    public IReadOnlyCollection<InventoryAdjustmentDetail> Details => _details;

    protected InventoryAdjustment() { }

    private InventoryAdjustment(
        int warehouseId,
        long? stocktakingId,
        long? inventoryTransferId,
        InventoryAdjustmentType adjustmentType,
        int createdByUserId,
        string reason,
        DateTime? submittedAt = null)
    {
        if (warehouseId <= 0 || createdByUserId <= 0)
            throw new DomainException("المستودع ومنشئ التسوية مطلوبان.");
        if (string.IsNullOrWhiteSpace(reason) || reason.Trim().Length < 3)
            throw new DomainException("سبب التسوية يجب أن يكون 3 أحرف على الأقل.");

        WarehouseId = warehouseId;
        StocktakingId = stocktakingId;
        InventoryTransferId = inventoryTransferId;
        AdjustmentType = adjustmentType;
        CreatedByUserId = createdByUserId;
        Reason = reason.Trim();
        Status = InventoryAdjustmentStatus.PendingApproval;
        SubmittedAt = submittedAt ?? DateTime.UtcNow;
    }

    public static InventoryAdjustment ForStocktake(
        int warehouseId,
        long stocktakingId,
        int createdByUserId,
        string reason,
        DateTime? submittedAt = null)
    {
        if (stocktakingId <= 0)
            throw new DomainException("معرّف الجرد المصدر مطلوب.");

        return new InventoryAdjustment(warehouseId, stocktakingId, null, InventoryAdjustmentType.StocktakeVariance, createdByUserId, reason, submittedAt);
    }

    public static InventoryAdjustment ForTransfer(
        int warehouseId,
        long inventoryTransferId,
        int createdByUserId,
        string reason,
        DateTime? submittedAt = null)
    {
        if (inventoryTransferId <= 0)
            throw new DomainException("معرّف التحويل المصدر مطلوب.");

        return new InventoryAdjustment(warehouseId, null, inventoryTransferId, InventoryAdjustmentType.TransferDiscrepancy, createdByUserId, reason, submittedAt);
    }

    public InventoryAdjustmentDetail AddDetail(long batchId, AdjustmentDirection direction, decimal quantity)
    {
        if (Status != InventoryAdjustmentStatus.PendingApproval)
            throw new DomainException("لا يمكن تعديل تفاصيل تسوية تم اتخاذ قرار بشأنها.");
        if (_details.Any(d => d.BatchId == batchId))
            throw new DomainException("لا يجوز تكرار الدفعة نفسها داخل التسوية الواحدة.");

        var detail = new InventoryAdjustmentDetail(InventoryAdjustmentId, batchId, direction, quantity);
        _details.Add(detail);
        return detail;
    }

    public void Approve(int approvedByUserId, DateTime approvedAt)
    {
        if (Status != InventoryAdjustmentStatus.PendingApproval)
            throw new DomainException("يمكن اعتماد التسويات قيد الانتظار فقط.");
        if (_details.Count == 0)
            throw new DomainException("التسوية يجب أن تحتوي على تفصيل واحد على الأقل.");
        if (approvedByUserId <= 0)
            throw new DomainException("معرّف معتمد التسوية مطلوب.");
        if (approvedByUserId == CreatedByUserId)
            throw new DomainException("لا يجوز لمنشئ التسوية اعتمادها بنفسه.");
        if (approvedAt < SubmittedAt)
            throw new DomainException("تاريخ الاعتماد لا يمكن أن يسبق تاريخ تقديم التسوية.");

        ApprovedByUserId = approvedByUserId;
        ApprovedAt = approvedAt;
        Status = InventoryAdjustmentStatus.Approved;
    }

    public void Reject()
    {
        if (Status != InventoryAdjustmentStatus.PendingApproval)
            throw new DomainException("يمكن رفض التسويات قيد الانتظار فقط.");

        Status = InventoryAdjustmentStatus.Rejected;
    }
}
