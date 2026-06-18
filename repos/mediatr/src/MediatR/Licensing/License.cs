using System;
using System.Diagnostics.CodeAnalysis;
using System.Security.Claims;

namespace MediatR.Licensing;
internal class License
{
    internal License(params Claim[] claims) : this(new ClaimsPrincipal(new ClaimsIdentity(claims)))
    {
        throw new System.NotImplementedException();
    }

    public License(ClaimsPrincipal claims)
    {
        throw new System.NotImplementedException();
    }

    public Guid? AccountId { get; }
    public string? CustomerId { get; }
    public string? SubscriptionId { get; }
    public DateTimeOffset? StartDate { get; }
    public DateTimeOffset? ExpirationDate { get; }
    public Edition? Edition { get; }
    public ProductType? ProductType { get; }
    public bool IsPerpetual { get; }
    public bool IsConfigured { get; }
}