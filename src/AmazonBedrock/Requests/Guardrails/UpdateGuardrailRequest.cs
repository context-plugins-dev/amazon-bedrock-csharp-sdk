using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Guardrails;

/// <summary>
/// The inputs of the UpdateGuardrail operation.
/// </summary>
public sealed record UpdateGuardrailRequest
{
    /// <summary>
    /// The unique identifier of the guardrail. This can be an ID or the ARN.
    /// </summary>
    public required string GuardrailIdentifier { get; init; }

    public GuardrailsRequestUpdateGuardrail? Body { get; init; }
}
