using EnterpriseInventory.Domain.Common;
using EnterpriseInventory.Domain.Entities.Catalog;
using EnterpriseInventory.Domain.Entities.Organization;

namespace EnterpriseInventory.Domain.Entities.Forecasting;

public class Forecast
{
    public long ForecastId { get; private set; }
    public long ForecastRunId { get; private set; }
    public int WarehouseId { get; private set; }
    public int ItemId { get; private set; }
    public DateOnly ForecastStartDate { get; private set; }
    public decimal Week1Quantity { get; private set; }
    public decimal Week2Quantity { get; private set; }
    public decimal Week3Quantity { get; private set; }
    public decimal Week4Quantity { get; private set; }

    public ForecastRun ForecastRun { get; private set; } = null!;
    public Warehouse Warehouse { get; private set; } = null!;
    public Item Item { get; private set; } = null!;

    protected Forecast() { }

    public Forecast(
        long forecastRunId,
        int warehouseId,
        int itemId,
        DateOnly forecastStartDate,
        decimal week1Quantity,
        decimal week2Quantity,
        decimal week3Quantity,
        decimal week4Quantity)
    {
        if (forecastRunId <= 0 || warehouseId <= 0 || itemId <= 0)
            throw new DomainException("معرّف التشغيل والمستودع والصنف مطلوبة للتنبؤ.");
        if (week1Quantity < 0 || week2Quantity < 0 || week3Quantity < 0 || week4Quantity < 0)
            throw new DomainException("كميات التنبؤ الأسبوعية لا يمكن أن تكون سالبة.");

        ForecastRunId = forecastRunId;
        WarehouseId = warehouseId;
        ItemId = itemId;
        ForecastStartDate = forecastStartDate;
        Week1Quantity = week1Quantity;
        Week2Quantity = week2Quantity;
        Week3Quantity = week3Quantity;
        Week4Quantity = week4Quantity;
    }
}
