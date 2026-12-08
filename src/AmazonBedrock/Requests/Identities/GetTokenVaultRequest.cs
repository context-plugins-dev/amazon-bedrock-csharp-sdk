using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Identities;

/// <summary>
/// The inputs of the GetTokenVault operation.
/// </summary>
public sealed record GetTokenVaultRequest
{
    public IdentitiesGetTokenVaultRequest? Body { get; init; }
}
