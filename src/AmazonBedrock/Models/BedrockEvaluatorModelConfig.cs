using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record BedrockEvaluatorModelConfig
{
    /// <summary>
    /// The identifier of the Amazon Bedrock model to use for evaluation. Must be a supported foundation model available in your region.
    /// </summary>
    [JsonPropertyName("modelId")]
    public required string ModelId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("inferenceConfig")]
    public BedrockAgentcoreControlInferenceConfiguration? InferenceConfig { get; init; }

    /// <summary>
    /// Additional model-specific request fields to customize model behavior beyond the standard inference configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("additionalModelRequestFields")]
    public IReadOnlyDictionary<string, JsonElement>? AdditionalModelRequestFields
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BedrockEvaluatorModelConfig? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ModelId.ValueEquals(other.ModelId)
            && InferenceConfig.ValueEquals(other.InferenceConfig)
            && AdditionalModelRequestFields.ValueEquals(other.AdditionalModelRequestFields)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ModelId);
        hash.AddValue(InferenceConfig);
        hash.AddValue(AdditionalModelRequestFields);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
