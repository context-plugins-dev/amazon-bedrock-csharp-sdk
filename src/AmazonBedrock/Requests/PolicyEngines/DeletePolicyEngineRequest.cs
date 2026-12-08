namespace AmazonBedrock.Requests.PolicyEngines;

/// <summary>
/// The inputs of the DeletePolicyEngine operation.
/// </summary>
public sealed record DeletePolicyEngineRequest
{
    /// <summary>
    /// The unique identifier of the policy engine to be deleted. This must be a valid policy engine ID that exists within the account.
    /// </summary>
    public required string PolicyEngineId { get; init; }
}
