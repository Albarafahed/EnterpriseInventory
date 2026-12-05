using EnterpriseInventory.Domain.Common;
using EnterpriseInventory.Domain.Entities.Adjustments;
using EnterpriseInventory.Domain.Entities.Catalog;
using EnterpriseInventory.Domain.Entities.Forecasting;
using EnterpriseInventory.Domain.Entities.Inventory;
using EnterpriseInventory.Domain.Entities.Stocktakings;
using EnterpriseInventory.Domain.Entities.Transfers;

namespace EnterpriseInventory.Domain.Entities.Organization;

public class Warehouse
{
    public int WarehouseId { get; private set; }
    public string Code { get; private set; } = null!;
    public string Name { get; private set; } = null!;
    public bool IsActive { get; private set; }
    public DateTime CreatedAt { get; private set; }

    public ICollection<Device> Devices { get; private set; } = [];
    public ICollection<UserWarehouseAssignment> UserAssignments { get; private set; } = [];
    public ICollection<StockLimit> StockLimits { get; private set; } = [];
    public ICollection<StockBalance> StockBalances { get; private set; } = [];
    public ICollection<StockMovement> StockMovements { get; private set; } = [];
    public ICollection<InventoryTransfer> OutgoingTransfers { get; private set; } = [];
    public ICollection<InventoryTransfer> IncomingTransfers { get; private set; } = [];
    public ICollection<Stocktaking> Stocktakings { get; private set; } = [];
    public ICollection<InventoryAdjustment> InventoryAdjustments { get; private set; } = [];
    public ICollection<ForecastRun> ForecastRuns { get; private set; } = [];
    public ICollection<Forecast> Forecasts { get; private set; } = [];

    protected Warehouse() { }

    public Warehouse(string code, string name, DateTime? utcNow = null)
    {
        UpdateDetails(code, name);
        IsActive = true;
        CreatedAt = utcNow ?? DateTime.UtcNow;
    }

    public void UpdateDetails(string code, string name)
    {
        if (string.IsNullOrWhiteSpace(code) || code.Trim().Length < 2)
            throw new DomainException("رمز المستودع يجب أن يكون حرفين على الأقل.");
        if (string.IsNullOrWhiteSpace(name) || name.Trim().Length < 2)
            throw new DomainException("اسم المستودع يجب أن يكون حرفين على الأقل.");

        Code = code.Trim();
        Name = name.Trim();
    }

    public void Activate() => IsActive = true;
    public void Deactivate() => IsActive = false;
}
