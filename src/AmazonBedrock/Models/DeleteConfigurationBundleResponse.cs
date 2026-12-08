using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record DeleteConfigurationBundleResponse
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the deleted configuration bundle.
    /// </summary>
    [JsonPropertyName("bundleArn")]
    public required string BundleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier of the deleted configuration bundle.
    /// </summary>
    [JsonPropertyName("bundleId")]
    public required string BundleId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The status of the configuration bundle deletion operation.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusAmazonBedrockConfigurationBundlesApi Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
