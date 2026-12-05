namespace EnterpriseInventory.Domain.Enums;

public enum InventoryTransferStatus : byte
{
    Draft = 1,
    InTransit = 2,
    ReceivedWithDiscrepancy = 3,
    Closed = 4,
    Cancelled = 5
}

public enum StocktakingScope : byte
{
    FullWarehouse = 1,
    ByCategory = 2,
    PartialItems = 3
}

public enum StocktakingStatus : byte
{
    Open = 1,
    Submitted = 2,
    Completed = 3,
    Cancelled = 4
}

public enum InventoryAdjustmentType : byte
{
    StocktakeVariance = 1,
    TransferDiscrepancy = 2
}

public enum InventoryAdjustmentStatus : byte
{
    PendingApproval = 1,
    Approved = 2,
    Rejected = 3
}

public enum AdjustmentDirection : byte
{
    Increase = 1,
    Decrease = 2
}
