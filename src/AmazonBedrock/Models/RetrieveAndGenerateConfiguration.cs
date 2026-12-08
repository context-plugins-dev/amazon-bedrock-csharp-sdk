using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record RetrieveAndGenerateConfiguration
{
    /// <summary>
    /// The type of resource that contains your data for retrieving information and generating responses. If you choose to use EXTERNAL_SOURCES, then currently only Claude 3 Sonnet models for knowledge bases are supported.
    /// </summary>
    [JsonPropertyName("type")]
    public required TypeRetrieveAndGenerateConfiguration Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("knowledgeBaseConfiguration")]
    public KnowledgeBaseRetrieveAndGenerateConfiguration? KnowledgeBaseConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("externalSourcesConfiguration")]
    public ExternalSourcesRetrieveAndGenerateConfiguration? ExternalSourcesConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
