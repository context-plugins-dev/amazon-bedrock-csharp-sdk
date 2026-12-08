using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Identities;

/// <summary>
/// The inputs of the UpdateWorkloadIdentity operation.
/// </summary>
public sealed record UpdateWorkloadIdentityRequest
{
    public IdentitiesUpdateWorkloadIdentityRequest? Body { get; init; }
}
