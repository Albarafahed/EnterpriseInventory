using EnterpriseInventory.Domain.Common;
using EnterpriseInventory.Domain.Entities.Identity;
using EnterpriseInventory.Domain.Enums;

namespace EnterpriseInventory.Domain.Entities.Operations;

public class RejectedOperationReview
{
    public long RejectedOperationReviewId { get; private set; }
    public long StockOperationId { get; private set; }
    public string ReasonCode { get; private set; } = null!;
    public string RejectionReason { get; private set; } = null!;
    public RejectedOperationReviewStatus ReviewStatus { get; private set; }
    public string? ReviewDecisionReason { get; private set; }
    public int? ReviewedByUserId { get; private set; }
    public DateTime? ReviewedAt { get; private set; }
    public DateTime? ArchivedAt { get; private set; }

    public StockOperation StockOperation { get; private set; } = null!;
    public User? ReviewedByUser { get; private set; }

    protected RejectedOperationReview() { }

    public RejectedOperationReview(long stockOperationId, string reasonCode, string rejectionReason)
    {
        if (string.IsNullOrWhiteSpace(reasonCode))
            throw new DomainException("رمز سبب الرفض مطلوب.");
        if (string.IsNullOrWhiteSpace(rejectionReason) || rejectionReason.Trim().Length < 3)
            throw new DomainException("وصف سبب الرفض يجب أن يكون 3 أحرف على الأقل.");

        StockOperationId = stockOperationId;
        ReasonCode = reasonCode.Trim();
        RejectionReason = rejectionReason.Trim();
        ReviewStatus = RejectedOperationReviewStatus.PendingReview;
    }

    public void MarkCorrected(int reviewedByUserId, DateTime reviewedAt, string? decisionReason = null)
        => SetResolution(RejectedOperationReviewStatus.Corrected, reviewedByUserId, reviewedAt, decisionReason);

    public void Dismiss(int reviewedByUserId, DateTime reviewedAt, string decisionReason)
    {
        if (string.IsNullOrWhiteSpace(decisionReason))
            throw new DomainException("يجب توضيح سبب إغلاق/تجاهل العملية المرفوضة.");
        SetResolution(RejectedOperationReviewStatus.Dismissed, reviewedByUserId, reviewedAt, decisionReason);
    }

    public void Archive(int reviewedByUserId, DateTime archivedAt, string? decisionReason = null)
    {
        SetResolution(RejectedOperationReviewStatus.Archived, reviewedByUserId, archivedAt, decisionReason);
        ArchivedAt = archivedAt;
    }

    private void SetResolution(RejectedOperationReviewStatus status, int reviewedByUserId, DateTime reviewedAt, string? decisionReason)
    {
        if (reviewedByUserId <= 0)
            throw new DomainException("معرّف المراجع مطلوب.");
        if (ReviewStatus == RejectedOperationReviewStatus.Archived)
            throw new DomainException("العملية مؤرشفة بالفعل.");

        ReviewStatus = status;
        ReviewedByUserId = reviewedByUserId;
        ReviewedAt = reviewedAt;
        ReviewDecisionReason = string.IsNullOrWhiteSpace(decisionReason) ? null : decisionReason.Trim();
    }
}
