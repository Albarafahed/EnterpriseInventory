using EnterpriseInventory.Domain.Common;
using EnterpriseInventory.Domain.Enums;

namespace EnterpriseInventory.Domain.Entities.Catalog;

public class UnitOfMeasure
{
    public int UnitOfMeasureId { get; private set; }
    public string Code { get; private set; } = null!;
    public string Name { get; private set; } = null!;
    public byte DecimalPlaces { get; private set; }
    public CatalogStatus Status { get; private set; }

    public ICollection<Item> Items { get; private set; } = [];

    protected UnitOfMeasure() { }

    public UnitOfMeasure(string code, string name, byte decimalPlaces = 0)
    {
        Update(code, name, decimalPlaces);
        Status = CatalogStatus.Active;
    }

    public void Update(string code, string name, byte decimalPlaces)
    {
        if (string.IsNullOrWhiteSpace(code))
            throw new DomainException("رمز وحدة القياس مطلوب.");
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("اسم وحدة القياس مطلوب.");
        if (decimalPlaces > 3)
            throw new DomainException("عدد المنازل العشرية يجب أن يكون بين 0 و 3.");

        Code = code.Trim();
        Name = name.Trim();
        DecimalPlaces = decimalPlaces;
    }

    public void Activate() => Status = CatalogStatus.Active;
    public void Deactivate() => Status = CatalogStatus.Inactive;
}
