namespace EnterpriseInventory.Domain.Enums;

public enum AuditOutcome : byte
{
    Success = 1,
    FailedOrDenied = 2
}

public enum AuditActorType : byte
{
    User = 1,
    Device = 2,
    System = 3
}

public enum AiModelApprovalStatus : byte
{
    Training = 1,
    PendingApproval = 2,
    Approved = 3,
    Rejected = 4,
    Failed = 5
}

public enum ForecastRunType : byte
{
    Manual = 1,
    Scheduled = 2
}

public enum ForecastRunStatus : byte
{
    Running = 1,
    Succeeded = 2,
    Failed = 3
}

public enum ForecastScope : byte
{
    SingleWarehouse = 1,
    AllWarehouses = 2
}
