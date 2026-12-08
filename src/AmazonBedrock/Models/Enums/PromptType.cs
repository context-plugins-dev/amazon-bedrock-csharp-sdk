using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The step in the agent sequence that this prompt configuration applies to.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PromptType>))]
public sealed class PromptType : OpenStringEnum<PromptType>
{
    private PromptType(string value) : base(value)
    {
    }

    public static readonly PromptType PreProcessing = new("PRE_PROCESSING");

    public static readonly PromptType Orchestration = new("ORCHESTRATION");

    public static readonly PromptType PostProcessing = new("POST_PROCESSING");

    public static readonly PromptType KnowledgeBaseResponseGeneration = new("KNOWLEDGE_BASE_RESPONSE_GENERATION");

    public static readonly PromptType MemorySummarization = new("MEMORY_SUMMARIZATION");

    public TResult Match<TResult>(Func<TResult> onPreProcessing,
        Func<TResult> onOrchestration,
        Func<TResult> onPostProcessing,
        Func<TResult> onKnowledgeBaseResponseGeneration,
        Func<TResult> onMemorySummarization,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == PreProcessing => onPreProcessing(),
            _ when this == Orchestration => onOrchestration(),
            _ when this == PostProcessing => onPostProcessing(),
            _ when this == KnowledgeBaseResponseGeneration => onKnowledgeBaseResponseGeneration(),
            _ when this == MemorySummarization => onMemorySummarization(),
            _ => otherwise(Value)
        };

    public void Match(Action onPreProcessing,
        Action onOrchestration,
        Action onPostProcessing,
        Action onKnowledgeBaseResponseGeneration,
        Action onMemorySummarization,
        Action<string> otherwise)
    {
        if (this == PreProcessing) onPreProcessing();
        else if (this == Orchestration) onOrchestration();
        else if (this == PostProcessing) onPostProcessing();
        else if (this == KnowledgeBaseResponseGeneration) onKnowledgeBaseResponseGeneration();
        else if (this == MemorySummarization) onMemorySummarization();
        else otherwise(Value);
    }
}
