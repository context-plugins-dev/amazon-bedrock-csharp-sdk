using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Identities;

/// <summary>
/// The inputs of the DeleteWorkloadIdentity operation.
/// </summary>
public sealed record DeleteWorkloadIdentityRequest
{
    public IdentitiesDeleteWorkloadIdentityRequest? Body { get; init; }
}
