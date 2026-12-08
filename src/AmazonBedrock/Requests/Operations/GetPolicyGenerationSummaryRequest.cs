namespace AmazonBedrock.Requests.Operations;

/// <summary>
/// The inputs of the GetPolicyGenerationSummary operation.
/// </summary>
public sealed record GetPolicyGenerationSummaryRequest
{
    /// <summary>
    /// The unique identifier of the policy generation request to retrieve the summary for.
    /// </summary>
    public required string PolicyGenerationId { get; init; }

    /// <summary>
    /// The identifier of the policy engine associated with the policy generation request.
    /// </summary>
    public required string PolicyEngineId { get; init; }
}
