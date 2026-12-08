using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record StaticOverride
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the configuration bundle to apply.
    /// </summary>
    [JsonPropertyName("bundleArn")]
    public required string BundleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The version of the configuration bundle to apply.
    /// </summary>
    [JsonPropertyName("bundleVersion")]
    public required string BundleVersion
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
