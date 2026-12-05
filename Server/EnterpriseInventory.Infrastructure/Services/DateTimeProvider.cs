using EnterpriseInventory.Application.Abstractions.Services;

namespace EnterpriseInventory.Infrastructure.Services;

internal sealed class DateTimeProvider : IDateTimeProvider
{
    public DateTime UtcNow => DateTime.UtcNow;
}
