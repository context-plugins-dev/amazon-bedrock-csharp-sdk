using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record UpdateConfigurationBundleResponse
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the updated configuration bundle.
    /// </summary>
    [JsonPropertyName("bundleArn")]
    public required string BundleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier of the updated configuration bundle.
    /// </summary>
    [JsonPropertyName("bundleId")]
    public required string BundleId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The new version identifier created by this update.
    /// </summary>
    [JsonPropertyName("versionId")]
    public required string VersionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp when the configuration bundle was updated.
    /// </summary>
    [JsonPropertyName("updatedAt")]
    public required string UpdatedAt
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
