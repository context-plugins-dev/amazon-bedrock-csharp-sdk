using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Identities;

/// <summary>
/// The inputs of the SetTokenVaultCmk operation.
/// </summary>
public sealed record SetTokenVaultCmkRequest
{
    public IdentitiesSetTokenVaultCmkRequest? Body { get; init; }
}
