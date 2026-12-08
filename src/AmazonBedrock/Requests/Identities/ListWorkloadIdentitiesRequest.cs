using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Identities;

/// <summary>
/// The inputs of the ListWorkloadIdentities operation.
/// </summary>
public sealed record ListWorkloadIdentitiesRequest
{
    public IdentitiesListWorkloadIdentitiesRequest? Body { get; init; }
}
