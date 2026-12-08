using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record NeptuneAnalyticsConfiguration
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the Neptune Analytics vector store.
    /// </summary>
    [JsonPropertyName("graphArn")]
    public required string GraphArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("fieldMapping")]
    public required NeptuneAnalyticsFieldMapping FieldMapping
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
