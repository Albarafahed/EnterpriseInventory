using EnterpriseInventory.Domain.Common;
using EnterpriseInventory.Domain.Entities.Identity;
using EnterpriseInventory.Domain.Entities.Organization;
using EnterpriseInventory.Domain.Enums;

namespace EnterpriseInventory.Domain.Entities.Operations;

public class StockOperation
{
    private readonly List<OperationDetail> _details = [];

    public long StockOperationId { get; private set; }
    public Guid OperationId { get; private set; }
    public int DeviceId { get; private set; }
    public int UserId { get; private set; }
    public OperationType OperationType { get; private set; }
    public long DeviceSequenceNo { get; private set; }
    public DateTime ClientCreatedAt { get; private set; }
    public DateTime ClientOccurredAt { get; private set; }
    public DateTime ServerReceivedAt { get; private set; }
    public DateTime? EffectiveOccurredAt { get; private set; }
    public OperationCentralStatus CentralStatus { get; private set; }
    public DateTime? DecidedAt { get; private set; }
    public long? OriginalOperationId { get; private set; }

    public Device Device { get; private set; } = null!;
    public User User { get; private set; } = null!;
    public StockOperation? OriginalOperation { get; private set; }
    public StockOperation? CorrectionOperation { get; private set; }
    public RejectedOperationReview? RejectedOperationReview { get; private set; }

    public IReadOnlyCollection<OperationDetail> Details => _details;

    protected StockOperation() { }

    public StockOperation(
        Guid operationId,
        int deviceId,
        int userId,
        OperationType operationType,
        long deviceSequenceNo,
        DateTime clientCreatedAt,
        DateTime clientOccurredAt,
        DateTime? serverReceivedAt = null,
        long? originalOperationId = null)
    {
        if (operationId == Guid.Empty)
            throw new DomainException("معرّف العملية المولّد من الجهاز مطلوب.");
        if (deviceId <= 0 || userId <= 0)
            throw new DomainException("الجهاز والمستخدم مطلوبان للعملية المخزنية.");
        if (deviceSequenceNo <= 0)
            throw new DomainException("الرقم التسلسلي للجهاز يجب أن يكون أكبر من الصفر.");

        OperationId = operationId;
        DeviceId = deviceId;
        UserId = userId;
        OperationType = operationType;
        DeviceSequenceNo = deviceSequenceNo;
        ClientCreatedAt = clientCreatedAt;
        ClientOccurredAt = clientOccurredAt;
        ServerReceivedAt = serverReceivedAt ?? DateTime.UtcNow;
        CentralStatus = OperationCentralStatus.Received;
        OriginalOperationId = originalOperationId;
    }

    public OperationDetail AddDetail(
        int itemId,
        long? batchId,
        decimal quantity,
        string? proposedBatchNumber = null,
        string? proposedSupplierBatchNumber = null,
        DateOnly? proposedProductionDate = null,
        DateOnly? proposedExpiryDate = null)
    {
        if (CentralStatus != OperationCentralStatus.Received)
            throw new DomainException("لا يمكن إضافة تفاصيل لعملية تم حسمها مسبقاً.");

        if (OperationType == OperationType.Issue && batchId is null)
            throw new DomainException("عملية الصرف يجب أن تحدد الدفعة المطلوبة ولا تقبل دفعة مقترحة.");

        if (batchId is not null && _details.Any(d => d.BatchId == batchId))
            throw new DomainException("لا يجوز تكرار الدفعة نفسها داخل العملية الواحدة.");

        if (batchId is null && !string.IsNullOrWhiteSpace(proposedBatchNumber))
        {
            var normalized = proposedBatchNumber.Trim();
            if (_details.Any(d => d.BatchId is null && d.ItemId == itemId && string.Equals(d.ProposedBatchNumber, normalized, StringComparison.OrdinalIgnoreCase)))
                throw new DomainException("لا يجوز تكرار رقم الدفعة المقترحة لنفس الصنف داخل العملية الواحدة.");
        }

        var detail = new OperationDetail(
            StockOperationId,
            itemId,
            batchId,
            quantity,
            proposedBatchNumber,
            proposedSupplierBatchNumber,
            proposedProductionDate,
            proposedExpiryDate);

        _details.Add(detail);
        return detail;
    }

    public void Accept(DateTime effectiveOccurredAt, DateTime decidedAt)
    {
        if (CentralStatus != OperationCentralStatus.Received)
            throw new DomainException("لا يمكن قبول عملية تم اتخاذ قرار بشأنها مسبقاً.");
        if (_details.Count == 0)
            throw new DomainException("العملية يجب أن تحتوي على تفصيل واحد على الأقل.");
        if (_details.Any(d => d.BatchId is null))
            throw new DomainException("يجب ربط جميع التفاصيل بدفعات معتمدة قبل القبول المركزي.");
        if (decidedAt < ServerReceivedAt)
            throw new DomainException("وقت القرار المركزي لا يمكن أن يسبق وقت استلام الخادم.");

        EffectiveOccurredAt = effectiveOccurredAt;
        DecidedAt = decidedAt;
        CentralStatus = OperationCentralStatus.Accepted;
    }

    public RejectedOperationReview Reject(DateTime decidedAt, string reasonCode, string rejectionReason)
    {
        if (CentralStatus != OperationCentralStatus.Received)
            throw new DomainException("لا يمكن رفض عملية تم اتخاذ قرار بشأنها مسبقاً.");
        if (decidedAt < ServerReceivedAt)
            throw new DomainException("وقت القرار المركزي لا يمكن أن يسبق وقت استلام الخادم.");

        CentralStatus = OperationCentralStatus.Rejected;
        DecidedAt = decidedAt;
        RejectedOperationReview = new RejectedOperationReview(StockOperationId, reasonCode, rejectionReason);
        return RejectedOperationReview;
    }
}
