namespace AmazonBedrock.Requests.Guardrails;

/// <summary>
/// The inputs of the DeleteGuardrail operation.
/// </summary>
public sealed record DeleteGuardrailRequest
{
    /// <summary>
    /// The unique identifier of the guardrail. This can be an ID or the ARN.
    /// </summary>
    public required string GuardrailIdentifier { get; init; }

    /// <summary>
    /// The version of the guardrail.
    /// </summary>
    public string? GuardrailVersion { get; init; }
}
