using EnterpriseInventory.Domain.Common;
using EnterpriseInventory.Domain.Entities.Identity;
using EnterpriseInventory.Domain.Enums;

namespace EnterpriseInventory.Domain.Entities.Forecasting;

public class AiModelVersion
{
    public int AiModelVersionId { get; private set; }
    public string VersionLabel { get; private set; } = null!;
    public string Algorithm { get; private set; } = null!;
    public AiModelApprovalStatus ApprovalStatus { get; private set; }
    public DateTime TrainingStartedAt { get; private set; }
    public DateTime? TrainingEndedAt { get; private set; }
    public string? EvaluationMetricsJson { get; private set; }
    public string? ModelArtifactPath { get; private set; }
    public string? FailureMessage { get; private set; }
    public string? DecisionReason { get; private set; }
    public DateTime? DecidedAt { get; private set; }
    public bool IsCurrent { get; private set; }
    public int RequestedByUserId { get; private set; }
    public int? DecidedByUserId { get; private set; }

    public User RequestedByUser { get; private set; } = null!;
    public User? DecidedByUser { get; private set; }
    public ICollection<ForecastRun> ForecastRuns { get; private set; } = [];

    protected AiModelVersion() { }

    public AiModelVersion(string versionLabel, string algorithm, int requestedByUserId, DateTime? trainingStartedAt = null)
    {
        if (string.IsNullOrWhiteSpace(versionLabel) || string.IsNullOrWhiteSpace(algorithm))
            throw new DomainException("تسمية الإصدار والخوارزمية مطلوبتان.");
        if (requestedByUserId <= 0)
            throw new DomainException("معرّف طالب التدريب مطلوب.");

        VersionLabel = versionLabel.Trim();
        Algorithm = algorithm.Trim();
        RequestedByUserId = requestedByUserId;
        ApprovalStatus = AiModelApprovalStatus.Training;
        TrainingStartedAt = trainingStartedAt ?? DateTime.UtcNow;
        IsCurrent = false;
    }

    public void CompleteTraining(DateTime trainingEndedAt, string evaluationMetricsJson, string modelArtifactPath)
    {
        if (ApprovalStatus != AiModelApprovalStatus.Training)
            throw new DomainException("النموذج ليس في حالة التدريب.");
        if (trainingEndedAt < TrainingStartedAt)
            throw new DomainException("وقت انتهاء التدريب لا يمكن أن يسبق وقت البدء.");
        if (string.IsNullOrWhiteSpace(modelArtifactPath))
            throw new DomainException("مسار ملف النموذج المدرب مطلوب.");

        TrainingEndedAt = trainingEndedAt;
        EvaluationMetricsJson = evaluationMetricsJson;
        ModelArtifactPath = modelArtifactPath.Trim();
        ApprovalStatus = AiModelApprovalStatus.PendingApproval;
    }

    public void FailTraining(DateTime endedAt, string failureMessage)
    {
        if (ApprovalStatus != AiModelApprovalStatus.Training)
            throw new DomainException("النموذج ليس في حالة التدريب.");
        if (endedAt < TrainingStartedAt)
            throw new DomainException("وقت فشل التدريب لا يمكن أن يسبق وقت البدء.");
        if (string.IsNullOrWhiteSpace(failureMessage))
            throw new DomainException("رسالة الفشل مطلوبة.");

        TrainingEndedAt = endedAt;
        FailureMessage = failureMessage.Trim();
        ApprovalStatus = AiModelApprovalStatus.Failed;
        IsCurrent = false;
    }

    public void Approve(int decidedByUserId, DateTime decidedAt, bool setAsCurrent, string? reason = null)
    {
        if (ApprovalStatus != AiModelApprovalStatus.PendingApproval)
            throw new DomainException("يمكن اعتماد النموذج بعد انتهاء تقييمه فقط.");
        if (decidedByUserId <= 0)
            throw new DomainException("معرّف متخذ القرار مطلوب.");

        ApprovalStatus = AiModelApprovalStatus.Approved;
        DecidedByUserId = decidedByUserId;
        DecidedAt = decidedAt;
        DecisionReason = string.IsNullOrWhiteSpace(reason) ? null : reason.Trim();
        IsCurrent = setAsCurrent;
    }

    public void Reject(int decidedByUserId, DateTime decidedAt, string reason)
    {
        if (ApprovalStatus != AiModelApprovalStatus.PendingApproval)
            throw new DomainException("يمكن رفض النموذج وهو بانتظار الاعتماد فقط.");
        if (decidedByUserId <= 0 || string.IsNullOrWhiteSpace(reason))
            throw new DomainException("معرّف متخذ القرار وسبب الرفض مطلوبان.");

        ApprovalStatus = AiModelApprovalStatus.Rejected;
        DecidedByUserId = decidedByUserId;
        DecidedAt = decidedAt;
        DecisionReason = reason.Trim();
        IsCurrent = false;
    }

    public void SetAsCurrent()
    {
        if (ApprovalStatus != AiModelApprovalStatus.Approved)
            throw new DomainException("لا يمكن تعيين نموذج كحالي إلا إذا كان معتمداً.");
        IsCurrent = true;
    }

    public void UnsetAsCurrent() => IsCurrent = false;
}
