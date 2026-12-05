namespace EnterpriseInventory.Domain.Enums;

public enum UserStatus : byte
{
    Active = 1,
    Disabled = 2
}

public enum DeviceOperationalStatus : byte
{
    Operational = 1,
    LostClosed = 2,
    Retired = 3
}

public enum DeviceApprovalStatus : byte
{
    Pending = 1,
    Approved = 2,
    Rejected = 3
}

public enum DeviceActivationStatus : byte
{
    Inactive = 1,
    Active = 2
}
