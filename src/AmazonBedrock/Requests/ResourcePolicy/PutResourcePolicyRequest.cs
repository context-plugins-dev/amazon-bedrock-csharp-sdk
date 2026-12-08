using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.ResourcePolicy;

/// <summary>
/// The inputs of the PutResourcePolicy operation.
/// </summary>
public sealed record PutResourcePolicyRequest
{
    public ResourcePolicyRequest? Body { get; init; }
}
