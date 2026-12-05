using EnterpriseInventory.Domain.Common;
using EnterpriseInventory.Domain.Entities.Auditing;
using EnterpriseInventory.Domain.Entities.Operations;
using EnterpriseInventory.Domain.Entities.Quotas;
using EnterpriseInventory.Domain.Entities.Transfers;
using EnterpriseInventory.Domain.Enums;

namespace EnterpriseInventory.Domain.Entities.Organization;

public class Device
{
    public int DeviceId { get; private set; }
    public int WarehouseId { get; private set; }
    public string Code { get; private set; } = null!;
    public string? Name { get; private set; }
    public DeviceOperationalStatus Status { get; private set; }
    public DeviceApprovalStatus ApprovalStatus { get; private set; }
    public DeviceActivationStatus ActivationStatus { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? LastSeenAt { get; private set; }
    public DateTime? LastSuccessfulSyncAt { get; private set; }

    public Warehouse Warehouse { get; private set; } = null!;

    public ICollection<UserDeviceAssignment> UserAssignments { get; private set; } = [];
    public ICollection<StockOperation> StockOperations { get; private set; } = [];
    public ICollection<DeviceItemQuota> Quotas { get; private set; } = [];
    public ICollection<QuotaRequest> QuotaRequests { get; private set; } = [];
    public ICollection<InventoryTransfer> SentTransfers { get; private set; } = [];
    public ICollection<InventoryTransfer> ReceivedTransfers { get; private set; } = [];
    public ICollection<AuditLog> AuditLogs { get; private set; } = [];

    protected Device() { }

    public Device(int warehouseId, string code, string? name = null, DateTime? utcNow = null)
    {
        if (warehouseId <= 0)
            throw new DomainException("المستودع التابع له الجهاز مطلوب.");
        if (string.IsNullOrWhiteSpace(code) || code.Trim().Length < 2)
            throw new DomainException("رمز الجهاز يجب أن يكون حرفين على الأقل.");

        WarehouseId = warehouseId;
        Code = code.Trim();
        Name = string.IsNullOrWhiteSpace(name) ? null : name.Trim();
        Status = DeviceOperationalStatus.Operational;
        ApprovalStatus = DeviceApprovalStatus.Pending;
        ActivationStatus = DeviceActivationStatus.Inactive;
        CreatedAt = utcNow ?? DateTime.UtcNow;
    }

    public void Approve()
    {
        if (Status != DeviceOperationalStatus.Operational)
            throw new DomainException("لا يمكن اعتماد جهاز خارج الخدمة.");
        ApprovalStatus = DeviceApprovalStatus.Approved;
    }

    public void Reject()
    {
        ApprovalStatus = DeviceApprovalStatus.Rejected;
        ActivationStatus = DeviceActivationStatus.Inactive;
    }

    public void Activate()
    {
        if (ApprovalStatus != DeviceApprovalStatus.Approved || Status != DeviceOperationalStatus.Operational)
            throw new DomainException("لا يُسمح بتفعيل الجهاز إلا إذا كان معتمداً وفي الخدمة.");
        ActivationStatus = DeviceActivationStatus.Active;
    }

    public void Deactivate() => ActivationStatus = DeviceActivationStatus.Inactive;

    public void MarkLostClosed()
    {
        Status = DeviceOperationalStatus.LostClosed;
        ActivationStatus = DeviceActivationStatus.Inactive;
    }

    public void Retire()
    {
        Status = DeviceOperationalStatus.Retired;
        ActivationStatus = DeviceActivationStatus.Inactive;
    }

    public bool CanSync()
        => Status == DeviceOperationalStatus.Operational
           && ApprovalStatus == DeviceApprovalStatus.Approved
           && ActivationStatus == DeviceActivationStatus.Active;

    public void RecordHeartbeat(DateTime utcNow, bool syncSucceeded = false)
    {
        if (utcNow < CreatedAt)
            throw new DomainException("وقت الاتصال لا يمكن أن يسبق وقت إنشاء الجهاز.");

        LastSeenAt = utcNow;
        if (syncSucceeded)
            LastSuccessfulSyncAt = utcNow;
    }
}
