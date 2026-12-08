using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record CuratedQuery
{
    /// <summary>
    /// An example natural language query.
    /// </summary>
    [JsonPropertyName("naturalLanguage")]
    public required string NaturalLanguage
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The SQL equivalent of the natural language query.
    /// </summary>
    [JsonPropertyName("sql")]
    public required string Sql
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
