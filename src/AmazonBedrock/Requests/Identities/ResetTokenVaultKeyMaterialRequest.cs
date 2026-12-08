using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Identities;

/// <summary>
/// The inputs of the ResetTokenVaultKeyMaterial operation.
/// </summary>
public sealed record ResetTokenVaultKeyMaterialRequest
{
    public IdentitiesResetTokenVaultKeyMaterialRequest? Body { get; init; }
}
