namespace AmazonBedrock.Requests.ConfigurationBundles;

/// <summary>
/// The inputs of the DeleteConfigurationBundle operation.
/// </summary>
public sealed record DeleteConfigurationBundleRequest
{
    /// <summary>
    /// The unique identifier of the configuration bundle to delete.
    /// </summary>
    public required string BundleId { get; init; }
}
