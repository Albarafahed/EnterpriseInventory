using EnterpriseInventory.Domain.Common;
using EnterpriseInventory.Domain.Entities.Adjustments;
using EnterpriseInventory.Domain.Entities.Identity;
using EnterpriseInventory.Domain.Entities.Organization;
using EnterpriseInventory.Domain.Enums;

namespace EnterpriseInventory.Domain.Entities.Stocktakings;

public class Stocktaking
{
    private readonly List<StocktakingDetail> _details = [];

    public long StocktakingId { get; private set; }
    public int WarehouseId { get; private set; }
    public int CreatedByUserId { get; private set; }
    public int? SubmittedByUserId { get; private set; }
    public StocktakingScope Scope { get; private set; }
    public StocktakingStatus Status { get; private set; }
    public string Purpose { get; private set; } = null!;
    public DateTime BalanceSnapshotAt { get; private set; }
    public byte[] RowVersion { get; private set; } = null!;

    public Warehouse Warehouse { get; private set; } = null!;
    public User CreatedByUser { get; private set; } = null!;
    public User? SubmittedByUser { get; private set; }

    public IReadOnlyCollection<StocktakingDetail> Details => _details;
    public ICollection<InventoryAdjustment> Adjustments { get; private set; } = [];

    protected Stocktaking() { }

    public Stocktaking(
        int warehouseId,
        int createdByUserId,
        StocktakingScope scope,
        string purpose,
        DateTime? balanceSnapshotAt = null)
    {
        if (warehouseId <= 0 || createdByUserId <= 0)
            throw new DomainException("المستودع ومنشئ الجرد مطلوبان.");
        if (string.IsNullOrWhiteSpace(purpose) || purpose.Trim().Length < 3)
            throw new DomainException("الغرض من الجرد يجب أن يكون 3 أحرف على الأقل.");

        WarehouseId = warehouseId;
        CreatedByUserId = createdByUserId;
        Scope = scope;
        Status = StocktakingStatus.Open;
        Purpose = purpose.Trim();
        BalanceSnapshotAt = balanceSnapshotAt ?? DateTime.UtcNow;
    }

    public StocktakingDetail AddSnapshotDetail(long batchId, decimal systemQuantity)
    {
        if (Status != StocktakingStatus.Open)
            throw new DomainException("لا يمكن إضافة تفاصيل لجرد غير مفتوح.");
        if (_details.Any(d => d.BatchId == batchId))
            throw new DomainException("لا يجوز تكرار الدفعة نفسها في جلسة الجرد.");

        var detail = new StocktakingDetail(StocktakingId, batchId, systemQuantity);
        _details.Add(detail);
        return detail;
    }

    public void RecordCount(long batchId, decimal countedQuantity, int countedByUserId)
    {
        if (Status != StocktakingStatus.Open)
            throw new DomainException("لا يمكن تسجيل العد الفعلي بعد تقديم الجرد.");

        var detail = _details.FirstOrDefault(d => d.BatchId == batchId)
            ?? throw new DomainException("الدفعة غير موجودة ضمن نطاق جلسة الجرد.");

        detail.RecordCount(countedQuantity, countedByUserId);
    }

    public void Submit(int submittedByUserId)
    {
        if (Status != StocktakingStatus.Open)
            throw new DomainException("يمكن تقديم الجرد من الحالة المفتوحة فقط.");
        if (_details.Count == 0)
            throw new DomainException("لا يمكن تقديم جلسة جرد خالية من التفاصيل.");
        if (_details.Any(d => d.CountedQuantity is null))
            throw new DomainException("يجب إتمام عد جميع الدفعات المدرجة قبل تقديم الجرد.");
        if (submittedByUserId <= 0)
            throw new DomainException("معرّف مقدم الجرد مطلوب.");

        SubmittedByUserId = submittedByUserId;
        Status = StocktakingStatus.Submitted;
    }

    public void Complete()
    {
        if (Status != StocktakingStatus.Submitted)
            throw new DomainException("يمكن إكمال الجرد بعد تقديمه فقط.");

        Status = StocktakingStatus.Completed;
    }

    public void Cancel()
    {
        if (Status != StocktakingStatus.Open)
            throw new DomainException("لا يمكن إلغاء جرد بعد تقديمه أو إكماله.");

        Status = StocktakingStatus.Cancelled;
    }
}
