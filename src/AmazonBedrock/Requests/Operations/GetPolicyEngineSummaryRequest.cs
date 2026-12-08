namespace AmazonBedrock.Requests.Operations;

/// <summary>
/// The inputs of the GetPolicyEngineSummary operation.
/// </summary>
public sealed record GetPolicyEngineSummaryRequest
{
    /// <summary>
    /// The unique identifier of the policy engine to retrieve the summary for. This must be a valid policy engine ID that exists within the account.
    /// </summary>
    public required string PolicyEngineId { get; init; }
}
