using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record ImageExtractionConfiguration
{
    /// <summary>
    /// Whether image extraction is enabled or disabled.
    /// </summary>
    [JsonPropertyName("imageExtractionStatus")]
    public required ImageExtractionStatus ImageExtractionStatus
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
