using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record ExternalSourcesGenerationConfiguration
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("promptTemplate")]
    public PromptTemplate? PromptTemplate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("guardrailConfiguration")]
    public GuardrailConfiguration? GuardrailConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kbInferenceConfig")]
    public KbInferenceConfig? KbInferenceConfig { get; init; }

    /// <summary>
    /// Additional model parameters and their corresponding values not included in the text inference configuration for an external source. Takes in custom model parameters specific to the language model being used.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("additionalModelRequestFields")]
    public IReadOnlyDictionary<string, IReadOnlyDictionary<string, JsonElement>>? AdditionalModelRequestFields
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ExternalSourcesGenerationConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PromptTemplate.ValueEquals(other.PromptTemplate)
            && GuardrailConfiguration.ValueEquals(other.GuardrailConfiguration)
            && KbInferenceConfig.ValueEquals(other.KbInferenceConfig)
            && AdditionalModelRequestFields.ValueEquals(other.AdditionalModelRequestFields)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PromptTemplate);
        hash.AddValue(GuardrailConfiguration);
        hash.AddValue(KbInferenceConfig);
        hash.AddValue(AdditionalModelRequestFields);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
