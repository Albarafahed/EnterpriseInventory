using EnterpriseInventory.Domain.Common;
using EnterpriseInventory.Domain.Entities.Organization;

namespace EnterpriseInventory.Domain.Entities.Catalog;

public class StockLimit
{
    public int StockLimitId { get; private set; }
    public int WarehouseId { get; private set; }
    public int ItemId { get; private set; }
    public decimal MinQuantity { get; private set; }
    public decimal? MaxQuantity { get; private set; }

    public Warehouse Warehouse { get; private set; } = null!;
    public Item Item { get; private set; } = null!;

    protected StockLimit() { }

    public StockLimit(int warehouseId, int itemId, decimal minQuantity, decimal? maxQuantity = null)
    {
        if (warehouseId <= 0 || itemId <= 0)
            throw new DomainException("المستودع والصنف مطلوبان لتعريف حد المخزون.");

        WarehouseId = warehouseId;
        ItemId = itemId;
        UpdateLimits(minQuantity, maxQuantity);
    }

    public void UpdateLimits(decimal minQuantity, decimal? maxQuantity)
    {
        if (minQuantity < 0 || (maxQuantity is not null && maxQuantity.Value < 0))
            throw new DomainException("حدود المخزون لا يمكن أن تكون سالبة.");
        if (maxQuantity is not null && maxQuantity.Value < minQuantity)
            throw new DomainException("الحد الأعلى للمخزون لا يمكن أن يقل عن الحد الأدنى.");

        MinQuantity = minQuantity;
        MaxQuantity = maxQuantity;
    }
}
