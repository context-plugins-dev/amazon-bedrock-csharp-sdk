using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.PolicyEngines;

/// <summary>
/// The inputs of the CreatePolicyEngine operation.
/// </summary>
public sealed record CreatePolicyEngineRequest
{
    public PolicyEnginesRequest? Body { get; init; }
}
