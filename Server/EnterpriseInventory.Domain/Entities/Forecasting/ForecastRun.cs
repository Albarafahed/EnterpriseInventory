using EnterpriseInventory.Domain.Common;
using EnterpriseInventory.Domain.Entities.Identity;
using EnterpriseInventory.Domain.Entities.Organization;
using EnterpriseInventory.Domain.Enums;

namespace EnterpriseInventory.Domain.Entities.Forecasting;

public class ForecastRun
{
    public long ForecastRunId { get; private set; }
    public int? AiModelVersionId { get; private set; }
    public int? RequestedByUserId { get; private set; }
    public ForecastRunType RunType { get; private set; }
    public ForecastRunStatus Status { get; private set; }
    public ForecastScope Scope { get; private set; }
    public int? WarehouseId { get; private set; }
    public DateTime StartedAt { get; private set; }
    public DateTime? EndedAt { get; private set; }
    public string? FailureReason { get; private set; }

    public AiModelVersion? AiModelVersion { get; private set; }
    public User? RequestedByUser { get; private set; }
    public Warehouse? Warehouse { get; private set; }
    public ICollection<Forecast> Forecasts { get; private set; } = [];

    protected ForecastRun() { }

    private ForecastRun(
        ForecastRunType runType,
        int? requestedByUserId,
        ForecastScope scope,
        int? warehouseId,
        int? aiModelVersionId,
        DateTime? startedAt)
    {
        if (runType == ForecastRunType.Manual && (requestedByUserId is null || requestedByUserId <= 0))
            throw new DomainException("التشغيل اليدوي للتنبؤ يتطلب تحديد المستخدم.");
        if (runType == ForecastRunType.Scheduled && requestedByUserId is not null)
            throw new DomainException("التشغيل المجدول لا يرتبط بمستخدم يدوي.");
        if (scope == ForecastScope.SingleWarehouse && (warehouseId is null || warehouseId <= 0))
            throw new DomainException("نطاق المستودع الواحد يتطلب تحديد المستودع.");
        if (scope == ForecastScope.AllWarehouses && warehouseId is not null)
            throw new DomainException("نطاق جميع المستودعات لا يقبل تحديد مستودع منفرد.");

        RunType = runType;
        RequestedByUserId = requestedByUserId;
        Scope = scope;
        WarehouseId = warehouseId;
        AiModelVersionId = aiModelVersionId;
        Status = ForecastRunStatus.Running;
        StartedAt = startedAt ?? DateTime.UtcNow;
    }

    public static ForecastRun StartManual(int requestedByUserId, ForecastScope scope, int? warehouseId = null, int? aiModelVersionId = null, DateTime? startedAt = null)
        => new(ForecastRunType.Manual, requestedByUserId, scope, warehouseId, aiModelVersionId, startedAt);

    public static ForecastRun StartScheduled(ForecastScope scope, int? warehouseId = null, int? aiModelVersionId = null, DateTime? startedAt = null)
        => new(ForecastRunType.Scheduled, null, scope, warehouseId, aiModelVersionId, startedAt);

    public void MarkSucceeded(int aiModelVersionId, DateTime endedAt)
    {
        if (Status != ForecastRunStatus.Running)
            throw new DomainException("التشغيل ليس في حالة قيد التنفيذ.");
        if (aiModelVersionId <= 0)
            throw new DomainException("إصدار النموذج المستخدم مطلوب عند نجاح التنبؤ.");
        if (endedAt < StartedAt)
            throw new DomainException("وقت الانتهاء لا يمكن أن يسبق وقت البدء.");

        AiModelVersionId = aiModelVersionId;
        EndedAt = endedAt;
        FailureReason = null;
        Status = ForecastRunStatus.Succeeded;
    }

    public void MarkFailed(DateTime endedAt, string failureReason)
    {
        if (Status != ForecastRunStatus.Running)
            throw new DomainException("التشغيل ليس في حالة قيد التنفيذ.");
        if (endedAt < StartedAt)
            throw new DomainException("وقت الفشل لا يمكن أن يسبق وقت البدء.");
        if (string.IsNullOrWhiteSpace(failureReason))
            throw new DomainException("سبب الفشل مطلوب.");

        EndedAt = endedAt;
        FailureReason = failureReason.Trim();
        Status = ForecastRunStatus.Failed;
    }
}
