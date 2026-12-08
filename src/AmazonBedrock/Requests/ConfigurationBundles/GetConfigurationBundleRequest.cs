namespace AmazonBedrock.Requests.ConfigurationBundles;

/// <summary>
/// The inputs of the GetConfigurationBundle operation.
/// </summary>
public sealed record GetConfigurationBundleRequest
{
    /// <summary>
    /// The unique identifier of the configuration bundle to retrieve.
    /// </summary>
    public required string BundleId { get; init; }

    /// <summary>
    /// The branch name to get the latest version from. If not specified, returns the latest version on the mainline branch.
    /// </summary>
    public string? BranchName { get; init; }
}
