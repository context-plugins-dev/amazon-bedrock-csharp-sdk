using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The type of retrieval source.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RetrievalType>))]
public sealed class RetrievalType : OpenStringEnum<RetrievalType>
{
    private RetrievalType(string value) : base(value)
    {
    }

    public static readonly RetrievalType BedrockKnowledgeBase = new("BedrockKnowledgeBase");

    public static readonly RetrievalType BedrockAgentCoreMemory = new("BedrockAgentCoreMemory");

    public TResult Match<TResult>(Func<TResult> onBedrockKnowledgeBase,
        Func<TResult> onBedrockAgentCoreMemory,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == BedrockKnowledgeBase => onBedrockKnowledgeBase(),
            _ when this == BedrockAgentCoreMemory => onBedrockAgentCoreMemory(),
            _ => otherwise(Value)
        };

    public void Match(Action onBedrockKnowledgeBase, Action onBedrockAgentCoreMemory, Action<string> otherwise)
    {
        if (this == BedrockKnowledgeBase) onBedrockKnowledgeBase();
        else if (this == BedrockAgentCoreMemory) onBedrockAgentCoreMemory();
        else otherwise(Value);
    }
}
