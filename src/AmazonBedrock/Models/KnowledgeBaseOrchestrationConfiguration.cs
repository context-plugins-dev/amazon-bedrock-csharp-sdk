using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record KnowledgeBaseOrchestrationConfiguration
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("promptTemplate")]
    public KnowledgeBasePromptTemplate? PromptTemplate { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("inferenceConfig")]
    public PromptInferenceConfiguration? InferenceConfig { get; init; }

    /// <summary>
    /// The additional model-specific request parameters as key-value pairs to be included in the request to the foundation model.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("additionalModelRequestFields")]
    public IReadOnlyDictionary<string, IReadOnlyDictionary<string, JsonElement>>? AdditionalModelRequestFields
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("performanceConfig")]
    public BedrockAgentPerformanceConfiguration? PerformanceConfig { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(KnowledgeBaseOrchestrationConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PromptTemplate.ValueEquals(other.PromptTemplate)
            && InferenceConfig.ValueEquals(other.InferenceConfig)
            && AdditionalModelRequestFields.ValueEquals(other.AdditionalModelRequestFields)
            && PerformanceConfig.ValueEquals(other.PerformanceConfig)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PromptTemplate);
        hash.AddValue(InferenceConfig);
        hash.AddValue(AdditionalModelRequestFields);
        hash.AddValue(PerformanceConfig);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
