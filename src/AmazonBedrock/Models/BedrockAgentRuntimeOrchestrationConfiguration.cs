using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record BedrockAgentRuntimeOrchestrationConfiguration
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("promptTemplate")]
    public BedrockAgentRuntimePromptTemplate? PromptTemplate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("inferenceConfig")]
    public InferenceConfig? InferenceConfig { get; init; }

    /// <summary>
    /// Additional model parameters and corresponding values not included in the textInferenceConfig structure for a knowledge base. This allows users to provide custom model parameters specific to the language model being used.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("additionalModelRequestFields")]
    public IReadOnlyDictionary<string, IReadOnlyDictionary<string, JsonElement>>? AdditionalModelRequestFields
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("queryTransformationConfiguration")]
    public QueryTransformationConfiguration? QueryTransformationConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("performanceConfig")]
    public BedrockAgentRuntimePerformanceConfiguration? PerformanceConfig { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BedrockAgentRuntimeOrchestrationConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PromptTemplate.ValueEquals(other.PromptTemplate)
            && InferenceConfig.ValueEquals(other.InferenceConfig)
            && AdditionalModelRequestFields.ValueEquals(other.AdditionalModelRequestFields)
            && QueryTransformationConfiguration.ValueEquals(other.QueryTransformationConfiguration)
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
        hash.AddValue(QueryTransformationConfiguration);
        hash.AddValue(PerformanceConfig);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
