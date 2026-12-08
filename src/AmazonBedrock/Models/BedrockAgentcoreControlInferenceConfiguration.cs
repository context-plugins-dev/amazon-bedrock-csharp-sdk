using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record BedrockAgentcoreControlInferenceConfiguration
{
    /// <summary>
    /// The maximum number of tokens to generate in the model response during evaluation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maxTokens")]
    public int? MaxTokens { get; init; }

    /// <summary>
    /// The temperature value that controls randomness in the model's responses. Lower values produce more deterministic outputs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("temperature")]
    public double? Temperature { get; init; }

    /// <summary>
    /// The top-p sampling parameter that controls the diversity of the model's responses by limiting the cumulative probability of token choices.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("topP")]
    public double? TopP { get; init; }

    /// <summary>
    /// The list of sequences that will cause the model to stop generating tokens when encountered.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stopSequences")]
    public IReadOnlyList<string>? StopSequences { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BedrockAgentcoreControlInferenceConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return MaxTokens.ValueEquals(other.MaxTokens)
            && Temperature.ValueEquals(other.Temperature)
            && TopP.ValueEquals(other.TopP)
            && StopSequences.ValueEquals(other.StopSequences)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(MaxTokens);
        hash.AddValue(Temperature);
        hash.AddValue(TopP);
        hash.AddValue(StopSequences);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
