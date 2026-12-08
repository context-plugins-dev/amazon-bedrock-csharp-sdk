using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.PolicyGenerations;

/// <summary>
/// The inputs of the StartPolicyGeneration operation.
/// </summary>
public sealed record StartPolicyGenerationRequest
{
    /// <summary>
    /// The identifier of the policy engine that provides the context for policy generation. This engine's schema and tool context are used to ensure generated policies are valid and applicable.
    /// </summary>
    public required string PolicyEngineId { get; init; }

    public PolicyEnginesPolicyGenerationsRequest? Body { get; init; }
}
