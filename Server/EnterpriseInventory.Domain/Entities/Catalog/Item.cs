using EnterpriseInventory.Domain.Common;
using EnterpriseInventory.Domain.Entities.Forecasting;
using EnterpriseInventory.Domain.Entities.Inventory;
using EnterpriseInventory.Domain.Entities.Operations;
using EnterpriseInventory.Domain.Entities.Quotas;
using EnterpriseInventory.Domain.Enums;

namespace EnterpriseInventory.Domain.Entities.Catalog;

public class Item
{
    public int ItemId { get; private set; }
    public int CategoryId { get; private set; }
    public int BaseUnitOfMeasureId { get; private set; }
    public string Code { get; private set; } = null!;
    public string Name { get; private set; } = null!;
    public CatalogStatus Status { get; private set; }
    public string? Description { get; private set; }

    public Category Category { get; private set; } = null!;
    public UnitOfMeasure BaseUnitOfMeasure { get; private set; } = null!;

    public ICollection<Batch> Batches { get; private set; } = [];
    public ICollection<StockLimit> StockLimits { get; private set; } = [];
    public ICollection<OperationDetail> OperationDetails { get; private set; } = [];
    public ICollection<DeviceItemQuota> DeviceQuotas { get; private set; } = [];
    public ICollection<QuotaRequest> QuotaRequests { get; private set; } = [];
    public ICollection<Forecast> Forecasts { get; private set; } = [];

    protected Item() { }

    public Item(int categoryId, int baseUnitOfMeasureId, string code, string name, string? description = null)
    {
        if (categoryId <= 0)
            throw new DomainException("التصنيف مطلوب.");
        if (baseUnitOfMeasureId <= 0)
            throw new DomainException("وحدة القياس الأساسية مطلوبة.");

        CategoryId = categoryId;
        BaseUnitOfMeasureId = baseUnitOfMeasureId;
        UpdateDetails(code, name, description);
        Status = CatalogStatus.Active;
    }

    public void UpdateDetails(string code, string name, string? description)
    {
        if (string.IsNullOrWhiteSpace(code))
            throw new DomainException("رمز الصنف مطلوب.");
        if (string.IsNullOrWhiteSpace(name) || name.Trim().Length < 2)
            throw new DomainException("اسم الصنف يجب أن يكون حرفين على الأقل.");

        Code = code.Trim();
        Name = name.Trim();
        Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
    }

    public void ChangeClassification(int categoryId, int baseUnitOfMeasureId)
    {
        if (categoryId <= 0 || baseUnitOfMeasureId <= 0)
            throw new DomainException("التصنيف ووحدة القياس مطلوبان.");

        CategoryId = categoryId;
        BaseUnitOfMeasureId = baseUnitOfMeasureId;
    }

    public void Activate() => Status = CatalogStatus.Active;
    public void Deactivate() => Status = CatalogStatus.Inactive;
}
