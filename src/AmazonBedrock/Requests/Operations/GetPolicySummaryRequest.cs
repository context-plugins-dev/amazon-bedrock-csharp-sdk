namespace AmazonBedrock.Requests.Operations;

/// <summary>
/// The inputs of the GetPolicySummary operation.
/// </summary>
public sealed record GetPolicySummaryRequest
{
    /// <summary>
    /// The identifier of the policy engine that manages the policy to retrieve the summary for.
    /// </summary>
    public required string PolicyEngineId { get; init; }

    /// <summary>
    /// The unique identifier of the policy to retrieve the summary for. This must be a valid policy ID that exists within the specified policy engine.
    /// </summary>
    public required string PolicyId { get; init; }
}
