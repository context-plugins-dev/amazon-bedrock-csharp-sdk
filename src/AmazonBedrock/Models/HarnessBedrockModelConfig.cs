using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record HarnessBedrockModelConfig
{
    /// <summary>
    /// The Bedrock model ID.
    /// </summary>
    [JsonPropertyName("modelId")]
    public required string ModelId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The maximum number of tokens to allow in the generated response per iteration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maxTokens")]
    public int? MaxTokens { get; init; }

    /// <summary>
    /// The temperature to set when calling the model.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("temperature")]
    public double? Temperature { get; init; }

    /// <summary>
    /// The topP set when calling the model.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("topP")]
    public double? TopP { get; init; }

    /// <summary>
    /// The API format to use when calling the Bedrock provider.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("apiFormat")]
    public ApiFormat? ApiFormat { get; init; }

    /// <summary>
    /// Provider-specific parameters passed through to the model provider unchanged.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("additionalParams")]
    public IReadOnlyDictionary<string, JsonElement>? AdditionalParams
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(HarnessBedrockModelConfig? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ModelId.ValueEquals(other.ModelId)
            && MaxTokens.ValueEquals(other.MaxTokens)
            && Temperature.ValueEquals(other.Temperature)
            && TopP.ValueEquals(other.TopP)
            && ApiFormat.ValueEquals(other.ApiFormat)
            && AdditionalParams.ValueEquals(other.AdditionalParams)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ModelId);
        hash.AddValue(MaxTokens);
        hash.AddValue(Temperature);
        hash.AddValue(TopP);
        hash.AddValue(ApiFormat);
        hash.AddValue(AdditionalParams);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
