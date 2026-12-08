using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record DatasetVersionSummary
{
    /// <summary>
    /// The version number of this published snapshot.
    /// </summary>
    [JsonPropertyName("datasetVersion")]
    public required string DatasetVersion
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The number of examples in this version.
    /// </summary>
    [JsonPropertyName("exampleCount")]
    public required int ExampleCount { get; init; }

    /// <summary>
    /// The timestamp when this version was published.
    /// </summary>
    [JsonPropertyName("createdAt")]
    public required string CreatedAt
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
