namespace AmazonBedrock.Requests.Guardrails;

/// <summary>
/// The inputs of the GetGuardrail operation.
/// </summary>
public sealed record GetGuardrailRequest
{
    /// <summary>
    /// The unique identifier of the guardrail for which to get details. This can be an ID or the ARN.
    /// </summary>
    public required string GuardrailIdentifier { get; init; }

    /// <summary>
    /// The version of the guardrail for which to get details. If you don't specify a version, the response returns details for the DRAFT version.
    /// </summary>
    public string? GuardrailVersion { get; init; }
}
