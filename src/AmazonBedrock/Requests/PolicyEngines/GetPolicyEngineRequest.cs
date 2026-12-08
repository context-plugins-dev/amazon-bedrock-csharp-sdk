namespace AmazonBedrock.Requests.PolicyEngines;

/// <summary>
/// The inputs of the GetPolicyEngine operation.
/// </summary>
public sealed record GetPolicyEngineRequest
{
    /// <summary>
    /// The unique identifier of the policy engine to be retrieved. This must be a valid policy engine ID that exists within the account.
    /// </summary>
    public required string PolicyEngineId { get; init; }
}
