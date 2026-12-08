using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record PromptModelInferenceConfiguration
{
    /// <summary>
    /// Controls the randomness of the response. Choose a lower value for more predictable outputs and a higher value for more surprising outputs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("temperature")]
    public double? Temperature { get; init; }

    /// <summary>
    /// The percentage of most-likely candidates that the model considers for the next token.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("topP")]
    public double? TopP { get; init; }

    /// <summary>
    /// The maximum number of tokens to return in the response.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maxTokens")]
    public int? MaxTokens { get; init; }

    /// <summary>
    /// A list of strings that define sequences after which the model will stop generating.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stopSequences")]
    public IReadOnlyList<string>? StopSequences { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PromptModelInferenceConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Temperature.ValueEquals(other.Temperature)
            && TopP.ValueEquals(other.TopP)
            && MaxTokens.ValueEquals(other.MaxTokens)
            && StopSequences.ValueEquals(other.StopSequences)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Temperature);
        hash.AddValue(TopP);
        hash.AddValue(MaxTokens);
        hash.AddValue(StopSequences);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
