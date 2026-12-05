using EnterpriseInventory.Application.Abstractions.Persistence;
using EnterpriseInventory.Domain.Entities.Adjustments;
using EnterpriseInventory.Domain.Entities.Auditing;
using EnterpriseInventory.Domain.Entities.Catalog;
using EnterpriseInventory.Domain.Entities.Forecasting;
using EnterpriseInventory.Domain.Entities.Identity;
using EnterpriseInventory.Domain.Entities.Inventory;
using EnterpriseInventory.Domain.Entities.Operations;
using EnterpriseInventory.Domain.Entities.Organization;
using EnterpriseInventory.Domain.Entities.Quotas;
using EnterpriseInventory.Domain.Entities.Stocktakings;
using EnterpriseInventory.Domain.Entities.Transfers;
using Microsoft.EntityFrameworkCore;

namespace EnterpriseInventory.Infrastructure.Persistence.Context;

public partial class EnterpriseInventoryDbContext : DbContext, IUnitOfWork
{
    public EnterpriseInventoryDbContext(DbContextOptions<EnterpriseInventoryDbContext> options)
        : base(options)
    {
    }

    public DbSet<Permission> Permissions => Set<Permission>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<User> Users => Set<User>();

    public DbSet<Warehouse> Warehouses => Set<Warehouse>();
    public DbSet<Device> Devices => Set<Device>();
    public DbSet<UserWarehouseAssignment> UserWarehouseAssignments => Set<UserWarehouseAssignment>();
    public DbSet<UserDeviceAssignment> UserDeviceAssignments => Set<UserDeviceAssignment>();

    public DbSet<Category> Categories => Set<Category>();
    public DbSet<UnitOfMeasure> UnitsOfMeasure => Set<UnitOfMeasure>();
    public DbSet<Item> Items => Set<Item>();
    public DbSet<StockLimit> StockLimits => Set<StockLimit>();

    public DbSet<Batch> Batches => Set<Batch>();
    public DbSet<StockBalance> StockBalances => Set<StockBalance>();
    public DbSet<StockMovement> StockMovements => Set<StockMovement>();

    public DbSet<StockOperation> StockOperations => Set<StockOperation>();
    public DbSet<OperationDetail> OperationDetails => Set<OperationDetail>();
    public DbSet<RejectedOperationReview> RejectedOperationReviews => Set<RejectedOperationReview>();

    public DbSet<DeviceItemQuota> DeviceItemQuotas => Set<DeviceItemQuota>();
    public DbSet<QuotaRequest> QuotaRequests => Set<QuotaRequest>();
    public DbSet<DeviceItemQuotaVersion> DeviceItemQuotaVersions => Set<DeviceItemQuotaVersion>();

    public DbSet<InventoryTransfer> InventoryTransfers => Set<InventoryTransfer>();
    public DbSet<InventoryTransferDetail> InventoryTransferDetails => Set<InventoryTransferDetail>();

    public DbSet<Stocktaking> Stocktakings => Set<Stocktaking>();
    public DbSet<StocktakingDetail> StocktakingDetails => Set<StocktakingDetail>();

    public DbSet<InventoryAdjustment> InventoryAdjustments => Set<InventoryAdjustment>();
    public DbSet<InventoryAdjustmentDetail> InventoryAdjustmentDetails => Set<InventoryAdjustmentDetail>();

    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    public DbSet<AiModelVersion> AiModelVersions => Set<AiModelVersion>();
    public DbSet<ForecastRun> ForecastRuns => Set<ForecastRun>();
    public DbSet<Forecast> Forecasts => Set<Forecast>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(EnterpriseInventoryDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
