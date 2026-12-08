using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record PromptVariantAmazonBedrockVersionsApi
{
    /// <summary>
    /// The name of the prompt variant.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of prompt template to use.
    /// </summary>
    [JsonPropertyName("templateType")]
    public required TemplateTypePromptVariant TemplateType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("templateConfiguration")]
    public required PromptTemplateConfiguration TemplateConfiguration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier of the model or inference profile with which to run inference on the prompt.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("modelId")]
    public string? ModelId { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("inferenceConfiguration")]
    public PromptInferenceConfiguration? InferenceConfiguration { get; init; }

    /// <summary>
    /// An array of objects, each containing a key-value pair that defines a metadata tag and value to attach to a prompt variant.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("metadata")]
    public IReadOnlyList<PromptMetadataEntry>? Metadata { get; init; }

    /// <summary>
    /// Contains model-specific inference configurations that aren't in the inferenceConfiguration field. To see model-specific inference parameters, see Inference request parameters and response fields for foundation models.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("additionalModelRequestFields")]
    public IReadOnlyDictionary<string, JsonElement>? AdditionalModelRequestFields
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("genAiResource")]
    public PromptGenAiResource? GenAiResource { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PromptVariantAmazonBedrockVersionsApi? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && TemplateType.ValueEquals(other.TemplateType)
            && TemplateConfiguration.ValueEquals(other.TemplateConfiguration)
            && ModelId.ValueEquals(other.ModelId)
            && InferenceConfiguration.ValueEquals(other.InferenceConfiguration)
            && Metadata.ValueEquals(other.Metadata)
            && AdditionalModelRequestFields.ValueEquals(other.AdditionalModelRequestFields)
            && GenAiResource.ValueEquals(other.GenAiResource)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(TemplateType);
        hash.AddValue(TemplateConfiguration);
        hash.AddValue(ModelId);
        hash.AddValue(InferenceConfiguration);
        hash.AddValue(Metadata);
        hash.AddValue(AdditionalModelRequestFields);
        hash.AddValue(GenAiResource);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
