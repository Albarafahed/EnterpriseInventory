namespace EnterpriseInventory.Domain.Common;

/// <summary>
/// Represents a violation of a core business rule or domain invariant.
/// </summary>
public sealed class DomainException : Exception
{
    public string Code { get; }

    public DomainException(string message, string code = "DOMAIN_RULE_VIOLATION")
        : base(message)
    {
        Code = code;
    }
}
