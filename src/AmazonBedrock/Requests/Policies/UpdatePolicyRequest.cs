using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Policies;

/// <summary>
/// The inputs of the UpdatePolicy operation.
/// </summary>
public sealed record UpdatePolicyRequest
{
    /// <summary>
    /// The identifier of the policy engine that manages the policy to be updated. This ensures the policy is updated within the correct policy engine context.
    /// </summary>
    public required string PolicyEngineId { get; init; }

    /// <summary>
    /// The unique identifier of the policy to be updated. This must be a valid policy ID that exists within the specified policy engine.
    /// </summary>
    public required string PolicyId { get; init; }

    public PolicyEnginesPoliciesRequestUpdatePolicy? Body { get; init; }
}
