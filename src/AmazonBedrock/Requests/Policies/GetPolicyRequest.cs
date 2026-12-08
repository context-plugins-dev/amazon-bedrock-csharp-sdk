namespace AmazonBedrock.Requests.Policies;

/// <summary>
/// The inputs of the GetPolicy operation.
/// </summary>
public sealed record GetPolicyRequest
{
    /// <summary>
    /// The identifier of the policy engine that manages the policy to be retrieved.
    /// </summary>
    public required string PolicyEngineId { get; init; }

    /// <summary>
    /// The unique identifier of the policy to be retrieved. This must be a valid policy ID that exists within the specified policy engine.
    /// </summary>
    public required string PolicyId { get; init; }
}
