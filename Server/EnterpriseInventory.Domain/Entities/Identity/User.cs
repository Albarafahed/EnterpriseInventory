using EnterpriseInventory.Domain.Common;
using EnterpriseInventory.Domain.Entities.Adjustments;
using EnterpriseInventory.Domain.Entities.Auditing;
using EnterpriseInventory.Domain.Entities.Forecasting;
using EnterpriseInventory.Domain.Entities.Operations;
using EnterpriseInventory.Domain.Entities.Organization;
using EnterpriseInventory.Domain.Entities.Quotas;
using EnterpriseInventory.Domain.Entities.Stocktakings;
using EnterpriseInventory.Domain.Entities.Transfers;
using EnterpriseInventory.Domain.Enums;

namespace EnterpriseInventory.Domain.Entities.Identity;

public class User
{
    public int UserId { get; private set; }
    public int RoleId { get; private set; }
    public string Username { get; private set; } = null!;
    public string PasswordHash { get; private set; } = null!;
    public string FullName { get; private set; } = null!;
    public UserStatus Status { get; private set; }
    public long GrantMask { get; private set; }
    public long DenyMask { get; private set; }
    public DateTime? DisabledAt { get; private set; }

    public Role Role { get; private set; } = null!;

    public ICollection<UserWarehouseAssignment> WarehouseAssignments { get; private set; } = [];
    public ICollection<UserDeviceAssignment> DeviceAssignments { get; private set; } = [];
    public ICollection<StockOperation> StockOperations { get; private set; } = [];
    public ICollection<RejectedOperationReview> ReviewedRejections { get; private set; } = [];
    public ICollection<QuotaRequest> CreatedQuotaRequests { get; private set; } = [];
    public ICollection<QuotaRequest> DecidedQuotaRequests { get; private set; } = [];
    public ICollection<InventoryTransfer> CreatedTransfers { get; private set; } = [];
    public ICollection<InventoryTransfer> SentTransfers { get; private set; } = [];
    public ICollection<InventoryTransfer> ReceivedTransfers { get; private set; } = [];
    public ICollection<Stocktaking> CreatedStocktakings { get; private set; } = [];
    public ICollection<Stocktaking> SubmittedStocktakings { get; private set; } = [];
    public ICollection<StocktakingDetail> CountedStocktakingDetails { get; private set; } = [];
    public ICollection<InventoryAdjustment> CreatedAdjustments { get; private set; } = [];
    public ICollection<InventoryAdjustment> ApprovedAdjustments { get; private set; } = [];
    public ICollection<AuditLog> AuditLogs { get; private set; } = [];
    public ICollection<AiModelVersion> RequestedAiModels { get; private set; } = [];
    public ICollection<AiModelVersion> DecidedAiModels { get; private set; } = [];
    public ICollection<ForecastRun> ForecastRuns { get; private set; } = [];

    protected User() { }

    public User(int roleId, string username, string passwordHash, string fullName, long grantMask = 0, long denyMask = 0)
    {
        if (roleId <= 0)
            throw new DomainException("معرّف الدور غير صالح.");
        if (string.IsNullOrWhiteSpace(username) || username.Trim().Length < 3)
            throw new DomainException("اسم المستخدم يجب أن يكون 3 أحرف على الأقل.");
        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new DomainException("تجزئة كلمة المرور مطلوبة.");
        if (string.IsNullOrWhiteSpace(fullName) || fullName.Trim().Length < 2)
            throw new DomainException("الاسم الكامل يجب أن يكون حرفين على الأقل.");

        RoleId = roleId;
        Username = username.Trim();
        PasswordHash = passwordHash;
        FullName = fullName.Trim();
        Status = UserStatus.Active;
        DisabledAt = null;
        UpdatePermissionMasks(grantMask, denyMask);
    }

    public void ChangeRole(int roleId)
    {
        if (roleId <= 0)
            throw new DomainException("معرّف الدور غير صالح.");
        RoleId = roleId;
    }

    public void UpdateProfile(string fullName)
    {
        if (string.IsNullOrWhiteSpace(fullName) || fullName.Trim().Length < 2)
            throw new DomainException("الاسم الكامل يجب أن يكون حرفين على الأقل.");
        FullName = fullName.Trim();
    }

    public void UpdatePasswordHash(string passwordHash)
    {
        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new DomainException("تجزئة كلمة المرور مطلوبة.");
        PasswordHash = passwordHash;
    }

    public void UpdatePermissionMasks(long grantMask, long denyMask)
    {
        if (grantMask < 0 || denyMask < 0)
            throw new DomainException("أقنعة الصلاحيات لا يمكن أن تكون سالبة.");
        if ((grantMask & denyMask) != 0)
            throw new DomainException("لا يمكن منح ومنع الصلاحية نفسها للمستخدم في الوقت ذاته.");

        GrantMask = grantMask;
        DenyMask = denyMask;
    }

    public long CalculateEffectivePermissionMask(long rolePermissionMask)
        => (rolePermissionMask | GrantMask) & ~DenyMask;

    public bool HasPermission(long permissionBit, long rolePermissionMask)
        => (CalculateEffectivePermissionMask(rolePermissionMask) & permissionBit) == permissionBit;

    public void Disable(DateTime utcNow)
    {
        if (Status == UserStatus.Disabled)
            return;
        Status = UserStatus.Disabled;
        DisabledAt = utcNow;
    }

    public void Enable()
    {
        Status = UserStatus.Active;
        DisabledAt = null;
    }
}
