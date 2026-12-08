using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record AudioExtractionConfiguration
{
    /// <summary>
    /// Whether audio extraction is enabled or disabled.
    /// </summary>
    [JsonPropertyName("audioExtractionStatus")]
    public required AudioExtractionStatus AudioExtractionStatus
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
