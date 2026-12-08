using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The parsing strategy for the data source. For managed knowledge bases, the strategy that you can select depends on the embedding model that your knowledge base uses: If your knowledge base uses a native multimodal embedding model, specify MULTI_MODAL_EMBEDDINGS. With this strategy, files are sent directly to the embedding model instead of being parsed into text. This is the only strategy that is supported for these knowledge bases. Otherwise, specify SMART_PARSING. For more information, see Customize ingestion for managed knowledge bases.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ParsingStrategy>))]
public sealed class ParsingStrategy : OpenStringEnum<ParsingStrategy>
{
    private ParsingStrategy(string value) : base(value)
    {
    }

    public static readonly ParsingStrategy BedrockFoundationModel = new("BEDROCK_FOUNDATION_MODEL");

    public static readonly ParsingStrategy BedrockDataAutomation = new("BEDROCK_DATA_AUTOMATION");

    public static readonly ParsingStrategy SmartParsing = new("SMART_PARSING");

    public static readonly ParsingStrategy MultiModalEmbeddings = new("MULTI_MODAL_EMBEDDINGS");

    public TResult Match<TResult>(Func<TResult> onBedrockFoundationModel,
        Func<TResult> onBedrockDataAutomation,
        Func<TResult> onSmartParsing,
        Func<TResult> onMultiModalEmbeddings,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == BedrockFoundationModel => onBedrockFoundationModel(),
            _ when this == BedrockDataAutomation => onBedrockDataAutomation(),
            _ when this == SmartParsing => onSmartParsing(),
            _ when this == MultiModalEmbeddings => onMultiModalEmbeddings(),
            _ => otherwise(Value)
        };

    public void Match(Action onBedrockFoundationModel,
        Action onBedrockDataAutomation,
        Action onSmartParsing,
        Action onMultiModalEmbeddings,
        Action<string> otherwise)
    {
        if (this == BedrockFoundationModel) onBedrockFoundationModel();
        else if (this == BedrockDataAutomation) onBedrockDataAutomation();
        else if (this == SmartParsing) onSmartParsing();
        else if (this == MultiModalEmbeddings) onMultiModalEmbeddings();
        else otherwise(Value);
    }
}
