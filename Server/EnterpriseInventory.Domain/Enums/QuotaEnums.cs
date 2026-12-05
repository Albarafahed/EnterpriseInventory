namespace EnterpriseInventory.Domain.Enums;

public enum QuotaRequestType : byte
{
    InitialAllocation = 1,
    RenewalIncrease = 2,
    Reduction = 3,
    Release = 4
}

public enum QuotaRequestStatus : byte
{
    Pending = 1,
    Approved = 2,
    Rejected = 3,
    Cancelled = 4
}
