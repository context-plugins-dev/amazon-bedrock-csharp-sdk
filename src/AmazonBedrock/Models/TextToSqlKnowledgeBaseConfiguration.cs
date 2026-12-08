using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record TextToSqlKnowledgeBaseConfiguration
{
    /// <summary>
    /// The ARN of the knowledge base
    /// </summary>
    [JsonPropertyName("knowledgeBaseArn")]
    public required string KnowledgeBaseArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
