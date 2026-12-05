using EnterpriseInventory.Domain.Common;
using EnterpriseInventory.Domain.Entities.Identity;
using EnterpriseInventory.Domain.Entities.Organization;
using EnterpriseInventory.Domain.Enums;

namespace EnterpriseInventory.Domain.Entities.Auditing;

public class AuditLog
{
    public long AuditLogId { get; private set; }
    public string EventType { get; private set; } = null!;
    public string EntityType { get; private set; } = null!;
    public string EntityId { get; private set; } = null!;
    public AuditOutcome Outcome { get; private set; }
    public AuditActorType ActorType { get; private set; }
    public int? UserId { get; private set; }
    public int? DeviceId { get; private set; }
    public string? ChangesJson { get; private set; }
    public DateTime OccurredAt { get; private set; }

    public User? User { get; private set; }
    public Device? Device { get; private set; }

    protected AuditLog() { }

    private AuditLog(
        string eventType,
        string entityType,
        string entityId,
        AuditOutcome outcome,
        AuditActorType actorType,
        int? userId,
        int? deviceId,
        string? changesJson,
        DateTime? occurredAt)
    {
        if (string.IsNullOrWhiteSpace(eventType) || string.IsNullOrWhiteSpace(entityType) || string.IsNullOrWhiteSpace(entityId))
            throw new DomainException("نوع الحدث ونوع الكيان ومعرّفه مطلوبة لسجل التدقيق.");

        EventType = eventType.Trim();
        EntityType = entityType.Trim();
        EntityId = entityId.Trim();
        Outcome = outcome;
        ActorType = actorType;
        UserId = userId;
        DeviceId = deviceId;
        ChangesJson = changesJson;
        OccurredAt = occurredAt ?? DateTime.UtcNow;
    }

    public static AuditLog ByUser(string eventType, string entityType, string entityId, AuditOutcome outcome, int userId, int? deviceId = null, string? changesJson = null, DateTime? occurredAt = null)
    {
        if (userId <= 0)
            throw new DomainException("معرّف المستخدم مطلوب لسجل التدقيق.");
        return new AuditLog(eventType, entityType, entityId, outcome, AuditActorType.User, userId, deviceId, changesJson, occurredAt);
    }

    public static AuditLog ByDevice(string eventType, string entityType, string entityId, AuditOutcome outcome, int deviceId, string? changesJson = null, DateTime? occurredAt = null)
    {
        if (deviceId <= 0)
            throw new DomainException("معرّف الجهاز مطلوب لسجل التدقيق.");
        return new AuditLog(eventType, entityType, entityId, outcome, AuditActorType.Device, null, deviceId, changesJson, occurredAt);
    }

    public static AuditLog BySystem(string eventType, string entityType, string entityId, AuditOutcome outcome, string? changesJson = null, DateTime? occurredAt = null)
        => new AuditLog(eventType, entityType, entityId, outcome, AuditActorType.System, null, null, changesJson, occurredAt);
}
