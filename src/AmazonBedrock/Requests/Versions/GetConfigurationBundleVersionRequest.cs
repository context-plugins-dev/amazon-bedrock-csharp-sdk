namespace AmazonBedrock.Requests.Versions;

/// <summary>
/// The inputs of the GetConfigurationBundleVersion operation.
/// </summary>
public sealed record GetConfigurationBundleVersionRequest
{
    /// <summary>
    /// The unique identifier of the configuration bundle.
    /// </summary>
    public required string BundleId { get; init; }

    /// <summary>
    /// The version identifier of the configuration bundle version to retrieve.
    /// </summary>
    public required string VersionId { get; init; }
}
