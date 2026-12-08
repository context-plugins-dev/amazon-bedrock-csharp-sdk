using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.AutomatedReasoningPolicies;

/// <summary>
/// The inputs of the CreateAutomatedReasoningPolicy operation.
/// </summary>
public sealed record CreateAutomatedReasoningPolicyRequest
{
    public AutomatedReasoningPoliciesRequest? Body { get; init; }
}
