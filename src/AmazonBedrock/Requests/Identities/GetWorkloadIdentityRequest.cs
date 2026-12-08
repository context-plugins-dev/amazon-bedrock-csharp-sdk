using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Identities;

/// <summary>
/// The inputs of the GetWorkloadIdentity operation.
/// </summary>
public sealed record GetWorkloadIdentityRequest
{
    public IdentitiesGetWorkloadIdentityRequest? Body { get; init; }
}
