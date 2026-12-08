using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record MetadataAttributeSchema
{
    /// <summary>
    /// The unique identifier for the metadata attribute. This key is used to reference the attribute in filter expressions and reranking configurations.
    /// </summary>
    [JsonPropertyName("key")]
    public required string Key
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The data type of the metadata attribute. The type determines how the attribute can be used in filter expressions and reranking.
    /// </summary>
    [JsonPropertyName("type")]
    public required TypeAmazonBedrockEvaluationJobsApi Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An optional description of the metadata attribute that provides additional context about its purpose and usage.
    /// </summary>
    [JsonPropertyName("description")]
    public required string Description
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
