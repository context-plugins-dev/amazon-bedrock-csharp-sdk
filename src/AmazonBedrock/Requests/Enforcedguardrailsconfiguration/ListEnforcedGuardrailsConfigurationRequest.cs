namespace AmazonBedrock.Requests.Enforcedguardrailsconfiguration;

/// <summary>
/// The inputs of the ListEnforcedGuardrailsConfiguration operation.
/// </summary>
public sealed record ListEnforcedGuardrailsConfigurationRequest
{
    /// <summary>
    /// Opaque continuation token of previous paginated response.
    /// </summary>
    public string? NextToken { get; init; }
}
