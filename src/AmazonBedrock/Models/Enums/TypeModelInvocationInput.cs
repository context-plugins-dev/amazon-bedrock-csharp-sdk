using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The step in the agent sequence.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeModelInvocationInput>))]
public sealed class TypeModelInvocationInput : OpenStringEnum<TypeModelInvocationInput>
{
    private TypeModelInvocationInput(string value) : base(value)
    {
    }

    public static readonly TypeModelInvocationInput PreProcessing = new("PRE_PROCESSING");

    public static readonly TypeModelInvocationInput Orchestration = new("ORCHESTRATION");

    public static readonly TypeModelInvocationInput KnowledgeBaseResponseGeneration = new(
        "KNOWLEDGE_BASE_RESPONSE_GENERATION");

    public static readonly TypeModelInvocationInput PostProcessing = new("POST_PROCESSING");

    public static readonly TypeModelInvocationInput RoutingClassifier = new("ROUTING_CLASSIFIER");

    public TResult Match<TResult>(Func<TResult> onPreProcessing,
        Func<TResult> onOrchestration,
        Func<TResult> onKnowledgeBaseResponseGeneration,
        Func<TResult> onPostProcessing,
        Func<TResult> onRoutingClassifier,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == PreProcessing => onPreProcessing(),
            _ when this == Orchestration => onOrchestration(),
            _ when this == KnowledgeBaseResponseGeneration => onKnowledgeBaseResponseGeneration(),
            _ when this == PostProcessing => onPostProcessing(),
            _ when this == RoutingClassifier => onRoutingClassifier(),
            _ => otherwise(Value)
        };

    public void Match(Action onPreProcessing,
        Action onOrchestration,
        Action onKnowledgeBaseResponseGeneration,
        Action onPostProcessing,
        Action onRoutingClassifier,
        Action<string> otherwise)
    {
        if (this == PreProcessing) onPreProcessing();
        else if (this == Orchestration) onOrchestration();
        else if (this == KnowledgeBaseResponseGeneration) onKnowledgeBaseResponseGeneration();
        else if (this == PostProcessing) onPostProcessing();
        else if (this == RoutingClassifier) onRoutingClassifier();
        else otherwise(Value);
    }
}
