using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record KendraKnowledgeBaseConfiguration
{
    /// <summary>
    /// The ARN of the Amazon Kendra index.
    /// </summary>
    [JsonPropertyName("kendraIndexArn")]
    public required string KendraIndexArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
