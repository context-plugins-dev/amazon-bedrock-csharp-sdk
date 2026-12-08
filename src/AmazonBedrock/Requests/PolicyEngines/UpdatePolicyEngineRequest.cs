using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.PolicyEngines;

/// <summary>
/// The inputs of the UpdatePolicyEngine operation.
/// </summary>
public sealed record UpdatePolicyEngineRequest
{
    /// <summary>
    /// The unique identifier of the policy engine to be updated.
    /// </summary>
    public required string PolicyEngineId { get; init; }

    public PolicyEnginesRequestUpdatePolicyEngine? Body { get; init; }
}
