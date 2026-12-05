using EnterpriseInventory.Domain.Common;
using EnterpriseInventory.Domain.Entities.Adjustments;
using EnterpriseInventory.Domain.Entities.Identity;
using EnterpriseInventory.Domain.Entities.Organization;
using EnterpriseInventory.Domain.Enums;

namespace EnterpriseInventory.Domain.Entities.Transfers;

public class InventoryTransfer
{
    private readonly List<InventoryTransferDetail> _details = [];

    public long InventoryTransferId { get; private set; }
    public int SourceWarehouseId { get; private set; }
    public int DestinationWarehouseId { get; private set; }
    public int CreatedByUserId { get; private set; }
    public int? SentByUserId { get; private set; }
    public int? ReceivedByUserId { get; private set; }
    public int? SentByDeviceId { get; private set; }
    public int? ReceivedByDeviceId { get; private set; }
    public InventoryTransferStatus Status { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? SentAt { get; private set; }
    public DateTime? ReceivedAt { get; private set; }
    public DateTime? ClosedAt { get; private set; }
    public DateTime? CancelledAt { get; private set; }
    public byte[] RowVersion { get; private set; } = null!;

    public Warehouse SourceWarehouse { get; private set; } = null!;
    public Warehouse DestinationWarehouse { get; private set; } = null!;
    public User CreatedByUser { get; private set; } = null!;
    public User? SentByUser { get; private set; }
    public User? ReceivedByUser { get; private set; }
    public Device? SentByDevice { get; private set; }
    public Device? ReceivedByDevice { get; private set; }

    public IReadOnlyCollection<InventoryTransferDetail> Details => _details;
    public ICollection<InventoryAdjustment> Adjustments { get; private set; } = [];

    protected InventoryTransfer() { }

    public InventoryTransfer(int sourceWarehouseId, int destinationWarehouseId, int createdByUserId, DateTime? createdAt = null)
    {
        if (sourceWarehouseId <= 0 || destinationWarehouseId <= 0 || createdByUserId <= 0)
            throw new DomainException("مستودع المصدر والوجهة ومنشئ التحويل مطلوبة.");
        if (sourceWarehouseId == destinationWarehouseId)
            throw new DomainException("مستودع المصدر يجب أن يختلف عن مستودع الوجهة.");

        SourceWarehouseId = sourceWarehouseId;
        DestinationWarehouseId = destinationWarehouseId;
        CreatedByUserId = createdByUserId;
        Status = InventoryTransferStatus.Draft;
        CreatedAt = createdAt ?? DateTime.UtcNow;
    }

    public InventoryTransferDetail AddDetail(long batchId, decimal sentQuantity)
    {
        if (Status != InventoryTransferStatus.Draft)
            throw new DomainException("لا يمكن تعديل تفاصيل التحويل بعد إرساله.");
        if (_details.Any(d => d.BatchId == batchId))
            throw new DomainException("لا يجوز تكرار الدفعة نفسها داخل التحويل الواحد.");

        var detail = new InventoryTransferDetail(InventoryTransferId, batchId, sentQuantity);
        _details.Add(detail);
        return detail;
    }

    public void Send(int sentByUserId, int sentByDeviceId, DateTime sentAt)
    {
        if (Status != InventoryTransferStatus.Draft)
            throw new DomainException("يمكن إرسال التحويل من حالة المسودة فقط.");
        if (_details.Count == 0)
            throw new DomainException("لا يمكن إرسال تحويل بدون تفاصيل.");
        if (sentByUserId <= 0 || sentByDeviceId <= 0)
            throw new DomainException("مستخدم الإرسال وجهاز الإرسال مطلوبان.");
        if (sentAt < CreatedAt)
            throw new DomainException("تاريخ الإرسال لا يمكن أن يسبق تاريخ الإنشاء.");

        SentByUserId = sentByUserId;
        SentByDeviceId = sentByDeviceId;
        SentAt = sentAt;
        Status = InventoryTransferStatus.InTransit;
    }

    public bool Receive(
        int receivedByUserId,
        int receivedByDeviceId,
        IReadOnlyDictionary<long, decimal> receivedQuantitiesByBatchId,
        DateTime receivedAt)
    {
        if (Status != InventoryTransferStatus.InTransit)
            throw new DomainException("يمكن تأكيد الاستلام للتحويلات قيد النقل فقط.");
        if (receivedByUserId <= 0 || receivedByDeviceId <= 0)
            throw new DomainException("مستخدم الاستلام وجهاز الاستلام مطلوبان.");
        if (SentAt is null || receivedAt < SentAt.Value)
            throw new DomainException("تاريخ الاستلام يجب أن يكون بعد تاريخ الإرسال.");

        var hasDiscrepancy = false;
        foreach (var detail in _details)
        {
            if (!receivedQuantitiesByBatchId.TryGetValue(detail.BatchId, out var receivedQty))
                throw new DomainException($"يجب إدخال الكمية المستلمة للدفعة رقم {detail.BatchId}.");

            detail.SetReceivedQuantity(receivedQty);
            if (receivedQty < detail.SentQuantity)
                hasDiscrepancy = true;
        }

        ReceivedByUserId = receivedByUserId;
        ReceivedByDeviceId = receivedByDeviceId;
        ReceivedAt = receivedAt;

        if (hasDiscrepancy)
        {
            Status = InventoryTransferStatus.ReceivedWithDiscrepancy;
        }
        else
        {
            Status = InventoryTransferStatus.Closed;
            ClosedAt = receivedAt;
        }

        return hasDiscrepancy;
    }

    public void CloseAfterDiscrepancyResolution(DateTime closedAt)
    {
        if (Status != InventoryTransferStatus.ReceivedWithDiscrepancy)
            throw new DomainException("يمكن إغلاق فرق التحويل من حالة وجود فرق فقط.");
        if (ReceivedAt is null || closedAt < ReceivedAt.Value)
            throw new DomainException("تاريخ الإغلاق لا يمكن أن يسبق تاريخ الاستلام.");

        Status = InventoryTransferStatus.Closed;
        ClosedAt = closedAt;
    }

    public void Cancel(DateTime cancelledAt)
    {
        if (Status != InventoryTransferStatus.Draft)
            throw new DomainException("لا يمكن إلغاء التحويل بعد إرساله.");
        if (cancelledAt < CreatedAt)
            throw new DomainException("تاريخ الإلغاء لا يمكن أن يسبق تاريخ الإنشاء.");

        Status = InventoryTransferStatus.Cancelled;
        CancelledAt = cancelledAt;
    }
}
