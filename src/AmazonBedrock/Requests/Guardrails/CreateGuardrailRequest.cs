using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Guardrails;

/// <summary>
/// The inputs of the CreateGuardrail operation.
/// </summary>
public sealed record CreateGuardrailRequest
{
    public GuardrailsRequestCreateGuardrail? Body { get; init; }
}
