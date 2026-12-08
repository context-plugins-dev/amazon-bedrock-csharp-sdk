namespace AmazonBedrock.Requests.PolicyGenerations;

/// <summary>
/// The inputs of the GetPolicyGeneration operation.
/// </summary>
public sealed record GetPolicyGenerationRequest
{
    /// <summary>
    /// The unique identifier of the policy generation request to be retrieved. This must be a valid generation ID from a previous StartPolicyGeneration call.
    /// </summary>
    public required string PolicyGenerationId { get; init; }

    /// <summary>
    /// The identifier of the policy engine associated with the policy generation request. This provides the context for the generation operation and schema validation.
    /// </summary>
    public required string PolicyEngineId { get; init; }
}
