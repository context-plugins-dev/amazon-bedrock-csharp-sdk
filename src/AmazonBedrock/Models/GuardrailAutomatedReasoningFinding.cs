using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

/// <summary>
/// Exactly one member is set.
/// </summary>
public record GuardrailAutomatedReasoningFinding
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("valid")]
    public GuardrailAutomatedReasoningValidFinding? Valid { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("invalid")]
    public GuardrailAutomatedReasoningInvalidFinding? Invalid { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("satisfiable")]
    public GuardrailAutomatedReasoningSatisfiableFinding? Satisfiable { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("impossible")]
    public GuardrailAutomatedReasoningImpossibleFinding? Impossible { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("translationAmbiguous")]
    public GuardrailAutomatedReasoningTranslationAmbiguousFinding? TranslationAmbiguous { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tooComplex")]
    public IReadOnlyDictionary<string, JsonElement>? TooComplex
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("noTranslations")]
    public IReadOnlyDictionary<string, JsonElement>? NoTranslations
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GuardrailAutomatedReasoningFinding? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Valid.ValueEquals(other.Valid)
            && Invalid.ValueEquals(other.Invalid)
            && Satisfiable.ValueEquals(other.Satisfiable)
            && Impossible.ValueEquals(other.Impossible)
            && TranslationAmbiguous.ValueEquals(other.TranslationAmbiguous)
            && TooComplex.ValueEquals(other.TooComplex)
            && NoTranslations.ValueEquals(other.NoTranslations)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Valid);
        hash.AddValue(Invalid);
        hash.AddValue(Satisfiable);
        hash.AddValue(Impossible);
        hash.AddValue(TranslationAmbiguous);
        hash.AddValue(TooComplex);
        hash.AddValue(NoTranslations);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
