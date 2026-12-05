using EnterpriseInventory.Domain.Common;
using EnterpriseInventory.Domain.Entities.Catalog;
using EnterpriseInventory.Domain.Entities.Organization;

namespace EnterpriseInventory.Domain.Entities.Quotas;

public class DeviceItemQuota
{
    private readonly List<DeviceItemQuotaVersion> _versions = [];

    public long DeviceItemQuotaId { get; private set; }
    public int DeviceId { get; private set; }
    public int ItemId { get; private set; }
    public byte[] RowVersion { get; private set; } = null!;

    public Device Device { get; private set; } = null!;
    public Item Item { get; private set; } = null!;

    public IReadOnlyCollection<DeviceItemQuotaVersion> Versions => _versions;

    protected DeviceItemQuota() { }

    public DeviceItemQuota(int deviceId, int itemId)
    {
        if (deviceId <= 0 || itemId <= 0)
            throw new DomainException("الجهاز والصنف مطلوبان لإنشاء الحصة.");

        DeviceId = deviceId;
        ItemId = itemId;
    }

    public DeviceItemQuotaVersion IssueNewVersion(decimal targetQuantity, long? quotaRequestId = null, DateTime? utcNow = null)
    {
        if (targetQuantity < 0)
            throw new DomainException("الكمية المستهدفة للحصة لا يمكن أن تكون سالبة.");

        if (_versions.Any(v => v.AcknowledgedAt is null))
            throw new DomainException("لا يمكن إصدار نسخة جديدة قبل إقرار الجهاز بالإصدار المعلق الحالي.");

        var latest = _versions.OrderByDescending(v => v.VersionNumber).FirstOrDefault();
        if (latest is not null && latest.TargetQuantity == targetQuantity)
            throw new DomainException("لا ننشئ إصداراً جديداً إذا لم تتغير الكمية المستهدفة.");

        var nextVersionNumber = (latest?.VersionNumber ?? 0) + 1;
        var version = new DeviceItemQuotaVersion(DeviceItemQuotaId, nextVersionNumber, targetQuantity, quotaRequestId, utcNow);
        _versions.Add(version);
        return version;
    }

    public void AcknowledgeVersion(int versionNumber, DateTime acknowledgedAt)
    {
        var version = _versions.FirstOrDefault(v => v.VersionNumber == versionNumber)
            ?? throw new DomainException("الإصدار المطلوب غير موجود.");

        if (_versions.Any(v => v.VersionNumber < versionNumber && v.AcknowledgedAt is null))
            throw new DomainException("إقرار الجهاز بالإصدارات يجب أن يكون متسلسلاً.");

        version.Acknowledge(acknowledgedAt);
    }
}
