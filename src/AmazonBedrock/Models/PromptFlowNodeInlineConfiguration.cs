using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record PromptFlowNodeInlineConfiguration
{
    /// <summary>
    /// The type of prompt template.
    /// </summary>
    [JsonPropertyName("templateType")]
    public required TemplateType TemplateType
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
    /// The unique identifier of the model or inference profile to run inference with.
    /// </summary>
    [JsonPropertyName("modelId")]
    public required string ModelId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("inferenceConfiguration")]
    public PromptInferenceConfiguration? InferenceConfiguration { get; init; }

    /// <summary>
    /// Additional fields to be included in the model request for the Prompt node.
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

    public virtual bool Equals(PromptFlowNodeInlineConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TemplateType.ValueEquals(other.TemplateType)
            && TemplateConfiguration.ValueEquals(other.TemplateConfiguration)
            && ModelId.ValueEquals(other.ModelId)
            && InferenceConfiguration.ValueEquals(other.InferenceConfiguration)
            && AdditionalModelRequestFields.ValueEquals(other.AdditionalModelRequestFields)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TemplateType);
        hash.AddValue(TemplateConfiguration);
        hash.AddValue(ModelId);
        hash.AddValue(InferenceConfiguration);
        hash.AddValue(AdditionalModelRequestFields);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
