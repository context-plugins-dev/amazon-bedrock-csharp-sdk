using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Identities;

/// <summary>
/// The inputs of the CreateWorkloadIdentity operation.
/// </summary>
public sealed record CreateWorkloadIdentityRequest
{
    public IdentitiesCreateWorkloadIdentityRequest? Body { get; init; }
}
