using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record FoundationModelSummary
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the foundation model.
    /// </summary>
    [JsonPropertyName("modelArn")]
    public required string ModelArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The model ID of the foundation model.
    /// </summary>
    [JsonPropertyName("modelId")]
    public required string ModelId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the model.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("modelName")]
    public string? ModelName { get; init; }

    /// <summary>
    /// The model's provider name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("providerName")]
    public string? ProviderName { get; init; }

    /// <summary>
    /// The input modalities that the model supports.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("inputModalities")]
    public IReadOnlyList<InputModality>? InputModalities { get; init; }

    /// <summary>
    /// The output modalities that the model supports.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("outputModalities")]
    public IReadOnlyList<OutputModality>? OutputModalities { get; init; }

    /// <summary>
    /// Indicates whether the model supports streaming.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("responseStreamingSupported")]
    public bool? ResponseStreamingSupported { get; init; }

    /// <summary>
    /// Whether the model supports fine-tuning or continual pre-training.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("customizationsSupported")]
    public IReadOnlyList<CustomizationsSupported>? CustomizationsSupported { get; init; }

    /// <summary>
    /// The inference types that the model supports.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("inferenceTypesSupported")]
    public IReadOnlyList<InferenceTypesSupported>? InferenceTypesSupported { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("modelLifecycle")]
    public FoundationModelLifecycle? ModelLifecycle { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FoundationModelSummary? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ModelArn.ValueEquals(other.ModelArn)
            && ModelId.ValueEquals(other.ModelId)
            && ModelName.ValueEquals(other.ModelName)
            && ProviderName.ValueEquals(other.ProviderName)
            && InputModalities.ValueEquals(other.InputModalities)
            && OutputModalities.ValueEquals(other.OutputModalities)
            && ResponseStreamingSupported.ValueEquals(other.ResponseStreamingSupported)
            && CustomizationsSupported.ValueEquals(other.CustomizationsSupported)
            && InferenceTypesSupported.ValueEquals(other.InferenceTypesSupported)
            && ModelLifecycle.ValueEquals(other.ModelLifecycle)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ModelArn);
        hash.AddValue(ModelId);
        hash.AddValue(ModelName);
        hash.AddValue(ProviderName);
        hash.AddValue(InputModalities);
        hash.AddValue(OutputModalities);
        hash.AddValue(ResponseStreamingSupported);
        hash.AddValue(CustomizationsSupported);
        hash.AddValue(InferenceTypesSupported);
        hash.AddValue(ModelLifecycle);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
