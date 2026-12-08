using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Policies;

/// <summary>
/// The inputs of the CreatePolicy operation.
/// </summary>
public sealed record CreatePolicyRequest
{
    /// <summary>
    /// The identifier of the policy engine which contains this policy. Policy engines group related policies and provide the execution context for policy evaluation.
    /// </summary>
    public required string PolicyEngineId { get; init; }

    public PolicyEnginesPoliciesRequest? Body { get; init; }
}
