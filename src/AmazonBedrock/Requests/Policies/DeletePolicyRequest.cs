namespace AmazonBedrock.Requests.Policies;

/// <summary>
/// The inputs of the DeletePolicy operation.
/// </summary>
public sealed record DeletePolicyRequest
{
    /// <summary>
    /// The identifier of the policy engine that manages the policy to be deleted. This ensures the policy is deleted from the correct policy engine context.
    /// </summary>
    public required string PolicyEngineId { get; init; }

    /// <summary>
    /// The unique identifier of the policy to be deleted. This must be a valid policy ID that exists within the specified policy engine.
    /// </summary>
    public required string PolicyId { get; init; }
}
