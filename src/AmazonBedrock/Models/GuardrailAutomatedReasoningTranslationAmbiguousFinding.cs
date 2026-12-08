using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record GuardrailAutomatedReasoningTranslationAmbiguousFinding
{
    /// <summary>
    /// Different logical interpretations that were detected during translation of the input.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("options")]
    public IReadOnlyList<GuardrailAutomatedReasoningTranslationOption>? Options { get; init; }

    /// <summary>
    /// Scenarios showing how the different translation options differ in meaning.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("differenceScenarios")]
    public IReadOnlyList<GuardrailAutomatedReasoningScenario>? DifferenceScenarios { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GuardrailAutomatedReasoningTranslationAmbiguousFinding? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Options.ValueEquals(other.Options)
            && DifferenceScenarios.ValueEquals(other.DifferenceScenarios)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Options);
        hash.AddValue(DifferenceScenarios);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
