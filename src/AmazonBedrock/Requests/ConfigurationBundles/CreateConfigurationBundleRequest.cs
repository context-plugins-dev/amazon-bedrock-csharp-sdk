using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.ConfigurationBundles;

/// <summary>
/// The inputs of the CreateConfigurationBundle operation.
/// </summary>
public sealed record CreateConfigurationBundleRequest
{
    public ConfigurationBundlesCreateRequest? Body { get; init; }
}
