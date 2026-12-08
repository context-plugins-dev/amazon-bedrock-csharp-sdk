using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record OutputFormat
{
    /// <summary>
    /// The type of structured output format.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; } = "json_schema";

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("structure")]
    public required OutputFormatStructure Structure
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
