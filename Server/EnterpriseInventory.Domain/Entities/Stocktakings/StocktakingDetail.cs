using EnterpriseInventory.Domain.Common;
using EnterpriseInventory.Domain.Entities.Identity;
using EnterpriseInventory.Domain.Entities.Inventory;

namespace EnterpriseInventory.Domain.Entities.Stocktakings;

public class StocktakingDetail
{
    public long StocktakingDetailId { get; private set; }
    public long StocktakingId { get; private set; }
    public long BatchId { get; private set; }
    public int? CountedByUserId { get; private set; }
    public decimal SystemQuantity { get; private set; }
    public decimal? CountedQuantity { get; private set; }
    public decimal? VarianceQuantity { get; private set; }

    public Stocktaking Stocktaking { get; private set; } = null!;
    public Batch Batch { get; private set; } = null!;
    public User? CountedByUser { get; private set; }

    protected StocktakingDetail() { }

    internal StocktakingDetail(long stocktakingId, long batchId, decimal systemQuantity)
    {
        if (batchId <= 0)
            throw new DomainException("الدفعة مطلوبة في تفاصيل الجرد.");
        if (systemQuantity < 0)
            throw new DomainException("الكمية النظامية لا يمكن أن تكون سالبة.");

        StocktakingId = stocktakingId;
        BatchId = batchId;
        SystemQuantity = systemQuantity;
    }

    internal void RecordCount(decimal countedQuantity, int countedByUserId)
    {
        if (countedQuantity < 0)
            throw new DomainException("الكمية المعدودة لا يمكن أن تكون سالبة.");
        if (countedByUserId <= 0)
            throw new DomainException("معرّف المستخدم القائم بالعد مطلوب.");

        CountedQuantity = countedQuantity;
        CountedByUserId = countedByUserId;
        VarianceQuantity = countedQuantity - SystemQuantity;
    }
}
