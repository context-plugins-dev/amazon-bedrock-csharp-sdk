namespace AmazonBedrock.Requests.Enforcedguardrailsconfiguration;

/// <summary>
/// The inputs of the DeleteEnforcedGuardrailConfiguration operation.
/// </summary>
public sealed record DeleteEnforcedGuardrailConfigurationRequest
{
    /// <summary>
    /// Unique ID for the account enforced configuration.
    /// </summary>
    public required string ConfigId { get; init; }
}
