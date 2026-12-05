using EnterpriseInventory.Domain.Common;

namespace EnterpriseInventory.Domain.Entities.Identity;

public class Permission
{
    public int PermissionId { get; private set; }
    public string Name { get; private set; } = null!;
    public long BitValue { get; private set; }
    public string? Description { get; private set; }

    protected Permission() { }

    public Permission(string name, long bitValue, string? description = null)
    {
        if (string.IsNullOrWhiteSpace(name) || name.Trim().Length < 2)
            throw new DomainException("اسم الصلاحية يجب أن يكون حرفين على الأقل.");

        if (bitValue <= 0 || (bitValue & (bitValue - 1)) != 0)
            throw new DomainException("القيمة الثنائية للصلاحية يجب أن تكون موجبة ومن قوى العدد 2 (0..62).");

        Name = name.Trim();
        BitValue = bitValue;
        Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
    }
}
