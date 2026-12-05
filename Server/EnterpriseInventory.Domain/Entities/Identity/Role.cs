using EnterpriseInventory.Domain.Common;

namespace EnterpriseInventory.Domain.Entities.Identity;

public class Role
{
    private readonly List<User> _users = [];

    public int RoleId { get; private set; }
    public string Name { get; private set; } = null!;
    public long PermissionMask { get; private set; }
    public string? Description { get; private set; }

    public IReadOnlyCollection<User> Users => _users;

    protected Role() { }

    public Role(string name, long permissionMask = 0, string? description = null)
    {
        UpdateDetails(name, description);
        SetPermissionMask(permissionMask);
    }

    public void UpdateDetails(string name, string? description)
    {
        if (string.IsNullOrWhiteSpace(name) || name.Trim().Length < 2)
            throw new DomainException("اسم الدور يجب أن يكون حرفين على الأقل.");

        Name = name.Trim();
        Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
    }

    public void SetPermissionMask(long permissionMask)
    {
        if (permissionMask < 0)
            throw new DomainException("قناع الصلاحيات للدور لا يمكن أن يكون سالباً.");

        PermissionMask = permissionMask;
    }
}
