using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

/// <summary>
/// Exactly one member is set.
/// </summary>
public record FlowNodeConfiguration
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("input")]
    public IReadOnlyDictionary<string, JsonElement>? Input
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("output")]
    public IReadOnlyDictionary<string, JsonElement>? Output
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("knowledgeBase")]
    public KnowledgeBaseFlowNodeConfiguration? KnowledgeBase { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("condition")]
    public ConditionFlowNodeConfiguration? Condition { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lex")]
    public LexFlowNodeConfiguration? Lex { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("prompt")]
    public PromptFlowNodeConfiguration? Prompt { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lambdaFunction")]
    public LambdaFunctionFlowNodeConfiguration? LambdaFunction { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("storage")]
    public StorageFlowNodeConfiguration? Storage { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("agent")]
    public AgentFlowNodeConfiguration? Agent { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("retrieval")]
    public RetrievalFlowNodeConfiguration? Retrieval { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("iterator")]
    public IReadOnlyDictionary<string, JsonElement>? Iterator
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("collector")]
    public IReadOnlyDictionary<string, JsonElement>? Collector
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("inlineCode")]
    public InlineCodeFlowNodeConfiguration? InlineCode { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("loop")]
    public LoopFlowNodeConfiguration? Loop { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("loopInput")]
    public IReadOnlyDictionary<string, JsonElement>? LoopInput
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("loopController")]
    public LoopControllerFlowNodeConfiguration? LoopController { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FlowNodeConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Input.ValueEquals(other.Input)
            && Output.ValueEquals(other.Output)
            && KnowledgeBase.ValueEquals(other.KnowledgeBase)
            && Condition.ValueEquals(other.Condition)
            && Lex.ValueEquals(other.Lex)
            && Prompt.ValueEquals(other.Prompt)
            && LambdaFunction.ValueEquals(other.LambdaFunction)
            && Storage.ValueEquals(other.Storage)
            && Agent.ValueEquals(other.Agent)
            && Retrieval.ValueEquals(other.Retrieval)
            && Iterator.ValueEquals(other.Iterator)
            && Collector.ValueEquals(other.Collector)
            && InlineCode.ValueEquals(other.InlineCode)
            && Loop.ValueEquals(other.Loop)
            && LoopInput.ValueEquals(other.LoopInput)
            && LoopController.ValueEquals(other.LoopController)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Input);
        hash.AddValue(Output);
        hash.AddValue(KnowledgeBase);
        hash.AddValue(Condition);
        hash.AddValue(Lex);
        hash.AddValue(Prompt);
        hash.AddValue(LambdaFunction);
        hash.AddValue(Storage);
        hash.AddValue(Agent);
        hash.AddValue(Retrieval);
        hash.AddValue(Iterator);
        hash.AddValue(Collector);
        hash.AddValue(InlineCode);
        hash.AddValue(Loop);
        hash.AddValue(LoopInput);
        hash.AddValue(LoopController);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
