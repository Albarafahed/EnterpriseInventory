using EnterpriseInventory.Domain.Common;
using EnterpriseInventory.Domain.Entities.Catalog;
using EnterpriseInventory.Domain.Entities.Identity;
using EnterpriseInventory.Domain.Entities.Organization;
using EnterpriseInventory.Domain.Enums;

namespace EnterpriseInventory.Domain.Entities.Quotas;

public class QuotaRequest
{
    public long QuotaRequestId { get; private set; }
    public int DeviceId { get; private set; }
    public int ItemId { get; private set; }
    public int CreatedByUserId { get; private set; }
    public int? DecidedByUserId { get; private set; }
    public QuotaRequestType RequestType { get; private set; }
    public decimal RequestedQuantity { get; private set; }
    public decimal? ApprovedQuantity { get; private set; }
    public QuotaRequestStatus Status { get; private set; }
    public string? DecisionReason { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? DecidedAt { get; private set; }
    public byte[] RowVersion { get; private set; } = null!;

    public Device Device { get; private set; } = null!;
    public Item Item { get; private set; } = null!;
    public User CreatedByUser { get; private set; } = null!;
    public User? DecidedByUser { get; private set; }
    public DeviceItemQuotaVersion? ProducedVersion { get; private set; }

    protected QuotaRequest() { }

    public QuotaRequest(
        int deviceId,
        int itemId,
        int createdByUserId,
        QuotaRequestType requestType,
        decimal requestedQuantity,
        DateTime? createdAt = null)
    {
        if (deviceId <= 0 || itemId <= 0 || createdByUserId <= 0)
            throw new DomainException("الجهاز والصنف ومنشئ الطلب مطلوبة.");
        if (requestedQuantity < 0)
            throw new DomainException("الكمية المطلوبة لا يمكن أن تكون سالبة.");

        DeviceId = deviceId;
        ItemId = itemId;
        CreatedByUserId = createdByUserId;
        RequestType = requestType;
        RequestedQuantity = requestedQuantity;
        Status = QuotaRequestStatus.Pending;
        CreatedAt = createdAt ?? DateTime.UtcNow;
    }

    public void Approve(int decidedByUserId, decimal approvedQuantity, DateTime decidedAt, string? reason = null)
    {
        EnsurePending(decidedByUserId, decidedAt);
        if (approvedQuantity < 0)
            throw new DomainException("الكمية الموافق عليها لا يمكن أن تكون سالبة.");

        Status = QuotaRequestStatus.Approved;
        DecidedByUserId = decidedByUserId;
        DecidedAt = decidedAt;
        ApprovedQuantity = approvedQuantity;
        DecisionReason = string.IsNullOrWhiteSpace(reason) ? null : reason.Trim();
    }

    public void Reject(int decidedByUserId, DateTime decidedAt, string reason)
    {
        EnsurePending(decidedByUserId, decidedAt);
        if (string.IsNullOrWhiteSpace(reason))
            throw new DomainException("يجب إدخال سبب رفض طلب الحصة.");

        Status = QuotaRequestStatus.Rejected;
        DecidedByUserId = decidedByUserId;
        DecidedAt = decidedAt;
        ApprovedQuantity = null;
        DecisionReason = reason.Trim();
    }

    public void Cancel(int decidedByUserId, DateTime decidedAt, string? reason = null)
    {
        EnsurePending(decidedByUserId, decidedAt);

        Status = QuotaRequestStatus.Cancelled;
        DecidedByUserId = decidedByUserId;
        DecidedAt = decidedAt;
        ApprovedQuantity = null;
        DecisionReason = string.IsNullOrWhiteSpace(reason) ? null : reason.Trim();
    }

    private void EnsurePending(int decidedByUserId, DateTime decidedAt)
    {
        if (Status != QuotaRequestStatus.Pending)
            throw new DomainException("لا يمكن اتخاذ قرار على طلب غير معلق.");
        if (decidedByUserId <= 0)
            throw new DomainException("معرّف متخذ القرار مطلوب.");
        if (decidedAt < CreatedAt)
            throw new DomainException("تاريخ القرار لا يمكن أن يسبق تاريخ إنشاء الطلب.");
    }
}
