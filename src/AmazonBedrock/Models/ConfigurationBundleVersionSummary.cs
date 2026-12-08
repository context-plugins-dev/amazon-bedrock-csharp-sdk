using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record ConfigurationBundleVersionSummary
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the configuration bundle.
    /// </summary>
    [JsonPropertyName("bundleArn")]
    public required string BundleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier of the configuration bundle.
    /// </summary>
    [JsonPropertyName("bundleId")]
    public required string BundleId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The version identifier of this configuration bundle version.
    /// </summary>
    [JsonPropertyName("versionId")]
    public required string VersionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lineageMetadata")]
    public VersionLineageMetadata? LineageMetadata { get; init; }

    /// <summary>
    /// The timestamp when this version was created.
    /// </summary>
    [JsonPropertyName("versionCreatedAt")]
    public required string VersionCreatedAt
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
