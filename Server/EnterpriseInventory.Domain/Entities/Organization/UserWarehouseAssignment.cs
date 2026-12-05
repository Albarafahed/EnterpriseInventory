using EnterpriseInventory.Domain.Common;
using EnterpriseInventory.Domain.Entities.Identity;

namespace EnterpriseInventory.Domain.Entities.Organization;

public class UserWarehouseAssignment
{
    public long UserWarehouseAssignmentId { get; private set; }
    public int UserId { get; private set; }
    public int WarehouseId { get; private set; }
    public DateTime AssignedAt { get; private set; }
    public DateTime? UnassignedAt { get; private set; }

    public User User { get; private set; } = null!;
    public Warehouse Warehouse { get; private set; } = null!;

    protected UserWarehouseAssignment() { }

    public UserWarehouseAssignment(int userId, int warehouseId, DateTime? assignedAt = null)
    {
        if (userId <= 0 || warehouseId <= 0)
            throw new DomainException("معرّف المستخدم والمستودع مطلوبان.");

        UserId = userId;
        WarehouseId = warehouseId;
        AssignedAt = assignedAt ?? DateTime.UtcNow;
    }

    public void EndAssignment(DateTime unassignedAt)
    {
        if (UnassignedAt is not null)
            throw new DomainException("هذا الارتباط منتهٍ مسبقاً.");
        if (unassignedAt <= AssignedAt)
            throw new DomainException("وقت إنهاء الارتباط يجب أن يكون بعد وقت بدئه.");

        UnassignedAt = unassignedAt;
    }

    public bool IsActiveAt(DateTime effectiveOccurredAt)
        => AssignedAt <= effectiveOccurredAt && (UnassignedAt is null || effectiveOccurredAt < UnassignedAt.Value);
}
