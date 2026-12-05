using EnterpriseInventory.Domain.Common;

namespace EnterpriseInventory.Domain.Entities.Quotas;

public class DeviceItemQuotaVersion
{
    public long DeviceItemQuotaVersionId { get; private set; }
    public long QuotaId { get; private set; }
    public long? QuotaRequestId { get; private set; }
    public int VersionNumber { get; private set; }
    public decimal TargetQuantity { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? AcknowledgedAt { get; private set; }

    public DeviceItemQuota Quota { get; private set; } = null!;
    public QuotaRequest? QuotaRequest { get; private set; }

    protected DeviceItemQuotaVersion() { }

    internal DeviceItemQuotaVersion(
        long quotaId,
        int versionNumber,
        decimal targetQuantity,
        long? quotaRequestId = null,
        DateTime? createdAt = null)
    {
        if (versionNumber < 1)
            throw new DomainException("رقم إصدار الحصة يجب أن يبدأ من 1.");
        if (targetQuantity < 0)
            throw new DomainException("الكمية المستهدفة لا يمكن أن تكون سالبة.");

        QuotaId = quotaId;
        VersionNumber = versionNumber;
        TargetQuantity = targetQuantity;
        QuotaRequestId = quotaRequestId;
        CreatedAt = createdAt ?? DateTime.UtcNow;
    }

    public void Acknowledge(DateTime acknowledgedAt)
    {
        if (AcknowledgedAt is not null)
            throw new DomainException("تم الإقرار بهذا الإصدار مسبقاً.");
        if (acknowledgedAt < CreatedAt)
            throw new DomainException("تاريخ الإقرار لا يمكن أن يسبق تاريخ إنشاء الإصدار.");

        AcknowledgedAt = acknowledgedAt;
    }
}
