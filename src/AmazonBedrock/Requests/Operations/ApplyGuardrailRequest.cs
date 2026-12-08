using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Operations;

/// <summary>
/// The inputs of the ApplyGuardrail operation.
/// </summary>
public sealed record ApplyGuardrailRequest
{
    /// <summary>
    /// The guardrail identifier used in the request to apply the guardrail.
    /// </summary>
    public required string GuardrailIdentifier { get; init; }

    /// <summary>
    /// The guardrail version used in the request to apply the guardrail.
    /// </summary>
    public required string GuardrailVersion { get; init; }

    public GuardrailVersionApplyRequest? Body { get; init; }
}
