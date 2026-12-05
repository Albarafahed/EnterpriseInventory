using EnterpriseInventory.Domain.Common;
using EnterpriseInventory.Domain.Enums;

namespace EnterpriseInventory.Domain.Entities.Catalog;

public class Category
{
    public int CategoryId { get; private set; }
    public string Code { get; private set; } = null!;
    public string Name { get; private set; } = null!;
    public CatalogStatus Status { get; private set; }

    public ICollection<Item> Items { get; private set; } = [];

    protected Category() { }

    public Category(string code, string name)
    {
        Update(code, name);
        Status = CatalogStatus.Active;
    }

    public void Update(string code, string name)
    {
        if (string.IsNullOrWhiteSpace(code))
            throw new DomainException("رمز التصنيف مطلوب.");
        if (string.IsNullOrWhiteSpace(name) || name.Trim().Length < 2)
            throw new DomainException("اسم التصنيف يجب أن يكون حرفين على الأقل.");

        Code = code.Trim();
        Name = name.Trim();
    }

    public void Activate() => Status = CatalogStatus.Active;
    public void Deactivate() => Status = CatalogStatus.Inactive;
}
