using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.ConfigurationBundles;

/// <summary>
/// The inputs of the UpdateConfigurationBundle operation.
/// </summary>
public sealed record UpdateConfigurationBundleRequest
{
    /// <summary>
    /// The unique identifier of the configuration bundle to update.
    /// </summary>
    public required string BundleId { get; init; }

    public ConfigurationBundlesRequest? Body { get; init; }
}
