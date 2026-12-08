using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record AgenticRetrieveSourceRetriever
{
    /// <summary>
    /// The unique identifier of the source retriever.
    /// </summary>
    [JsonPropertyName("identifier")]
    public required string Identifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
