using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record HarnessLiteLlmModelConfig
{
    /// <summary>
    /// The LiteLLM model identifier (e.g., "anthropic/claude-3-sonnet").
    /// </summary>
    [JsonPropertyName("modelId")]
    public required string ModelId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ARN of the API key in AgentCore Identity for authenticating with the model provider.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("apiKeyArn")]
    public string? ApiKeyArn { get; init; }

    /// <summary>
    /// The base URL for the model provider's API endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("apiBase")]
    public string? ApiBase { get; init; }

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

    public virtual bool Equals(HarnessLiteLlmModelConfig? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ModelId.ValueEquals(other.ModelId)
            && ApiKeyArn.ValueEquals(other.ApiKeyArn)
            && ApiBase.ValueEquals(other.ApiBase)
            && MaxTokens.ValueEquals(other.MaxTokens)
            && Temperature.ValueEquals(other.Temperature)
            && TopP.ValueEquals(other.TopP)
            && AdditionalParams.ValueEquals(other.AdditionalParams)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ModelId);
        hash.AddValue(ApiKeyArn);
        hash.AddValue(ApiBase);
        hash.AddValue(MaxTokens);
        hash.AddValue(Temperature);
        hash.AddValue(TopP);
        hash.AddValue(AdditionalParams);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
