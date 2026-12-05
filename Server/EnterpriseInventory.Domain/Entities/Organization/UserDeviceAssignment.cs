using EnterpriseInventory.Domain.Common;
using EnterpriseInventory.Domain.Entities.Identity;

namespace EnterpriseInventory.Domain.Entities.Organization;

public class UserDeviceAssignment
{
    public long UserDeviceAssignmentId { get; private set; }
    public int UserId { get; private set; }
    public int DeviceId { get; private set; }
    public DateTime AssignedAt { get; private set; }
    public DateTime? UnassignedAt { get; private set; }

    public User User { get; private set; } = null!;
    public Device Device { get; private set; } = null!;

    protected UserDeviceAssignment() { }

    public UserDeviceAssignment(int userId, int deviceId, DateTime? assignedAt = null)
    {
        if (userId <= 0 || deviceId <= 0)
            throw new DomainException("معرّف المستخدم والجهاز مطلوبان.");

        UserId = userId;
        DeviceId = deviceId;
        AssignedAt = assignedAt ?? DateTime.UtcNow;
    }

    public void EndAssignment(DateTime unassignedAt)
    {
        if (UnassignedAt is not null)
            throw new DomainException("ارتباط المستخدم بالجهاز منتهٍ مسبقاً.");
        if (unassignedAt <= AssignedAt)
            throw new DomainException("وقت فك الارتباط يجب أن يكون بعد وقت الارتباط.");

        UnassignedAt = unassignedAt;
    }

    public bool IsActiveAt(DateTime effectiveOccurredAt)
        => AssignedAt <= effectiveOccurredAt && (UnassignedAt is null || effectiveOccurredAt < UnassignedAt.Value);
}
