using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Enforcedguardrailsconfiguration;

/// <summary>
/// The inputs of the PutEnforcedGuardrailConfiguration operation.
/// </summary>
public sealed record PutEnforcedGuardrailConfigurationRequest
{
    public EnforcedGuardrailsConfigurationRequest? Body { get; init; }
}
