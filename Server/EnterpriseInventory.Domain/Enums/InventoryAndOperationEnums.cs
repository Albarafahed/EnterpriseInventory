namespace EnterpriseInventory.Domain.Enums;

public enum OperationType : byte
{
    Receipt = 1,
    Issue = 2
}

public enum OperationCentralStatus : byte
{
    Received = 1,
    Accepted = 2,
    Rejected = 3
}

public enum RejectedOperationReviewStatus : byte
{
    PendingReview = 1,
    Corrected = 2,
    Dismissed = 3,
    Archived = 4
}

public enum StockMovementType : byte
{
    ReceiptIn = 1,
    IssueOut = 2,
    TransferOut = 3,
    TransferIn = 4,
    AdjustmentIn = 5,
    AdjustmentOut = 6
}
