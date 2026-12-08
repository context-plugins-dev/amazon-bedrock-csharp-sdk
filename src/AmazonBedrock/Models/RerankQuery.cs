using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record RerankQuery
{
    /// <summary>
    /// The type of the query.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; } = "TEXT";

    [JsonPropertyName("textQuery")]
    public required RerankTextDocument TextQuery
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
