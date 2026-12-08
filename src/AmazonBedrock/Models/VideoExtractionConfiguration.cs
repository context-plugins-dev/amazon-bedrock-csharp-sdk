using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record VideoExtractionConfiguration
{
    /// <summary>
    /// Whether video extraction is enabled or disabled.
    /// </summary>
    [JsonPropertyName("videoExtractionStatus")]
    public required VideoExtractionStatus VideoExtractionStatus
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
