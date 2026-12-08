using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The type of resource that contains your data for retrieving information and generating responses. If you choose to use EXTERNAL_SOURCES, then currently only Anthropic Claude 3 Sonnet models for knowledge bases are supported.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeBedrockAgentRuntimeRetrieveAndGenerateConfiguration>))]
public sealed class TypeBedrockAgentRuntimeRetrieveAndGenerateConfiguration : OpenStringEnum<TypeBedrockAgentRuntimeRetrieveAndGenerateConfiguration>
{
    private TypeBedrockAgentRuntimeRetrieveAndGenerateConfiguration(string value) : base(value)
    {
    }

    public static readonly TypeBedrockAgentRuntimeRetrieveAndGenerateConfiguration KnowledgeBase = new(
        "KNOWLEDGE_BASE");

    public static readonly TypeBedrockAgentRuntimeRetrieveAndGenerateConfiguration ExternalSources = new(
        "EXTERNAL_SOURCES");

    public TResult Match<TResult>(Func<TResult> onKnowledgeBase,
        Func<TResult> onExternalSources,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == KnowledgeBase => onKnowledgeBase(),
            _ when this == ExternalSources => onExternalSources(),
            _ => otherwise(Value)
        };

    public void Match(Action onKnowledgeBase, Action onExternalSources, Action<string> otherwise)
    {
        if (this == KnowledgeBase) onKnowledgeBase();
        else if (this == ExternalSources) onExternalSources();
        else otherwise(Value);
    }
}
