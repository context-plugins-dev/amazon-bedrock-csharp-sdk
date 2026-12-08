using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record ParsingConfiguration
{
    /// <summary>
    /// The parsing strategy for the data source. For managed knowledge bases, the strategy that you can select depends on the embedding model that your knowledge base uses: If your knowledge base uses a native multimodal embedding model, specify MULTI_MODAL_EMBEDDINGS. With this strategy, files are sent directly to the embedding model instead of being parsed into text. This is the only strategy that is supported for these knowledge bases. Otherwise, specify SMART_PARSING. For more information, see Customize ingestion for managed knowledge bases.
    /// </summary>
    [JsonPropertyName("parsingStrategy")]
    public required ParsingStrategy ParsingStrategy
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("bedrockFoundationModelConfiguration")]
    public BedrockFoundationModelConfiguration? BedrockFoundationModelConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("bedrockDataAutomationConfiguration")]
    public BedrockDataAutomationConfiguration? BedrockDataAutomationConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
