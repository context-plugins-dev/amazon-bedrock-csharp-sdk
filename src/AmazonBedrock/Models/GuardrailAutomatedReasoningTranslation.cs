using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record GuardrailAutomatedReasoningTranslation
{
    /// <summary>
    /// The logical statements that serve as the foundation or assumptions for the claims.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("premises")]
    public IReadOnlyList<GuardrailAutomatedReasoningStatement>? Premises { get; init; }

    /// <summary>
    /// The logical statements that are being validated against the premises and policy rules.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("claims")]
    public IReadOnlyList<GuardrailAutomatedReasoningStatement>? Claims { get; init; }

    /// <summary>
    /// References to portions of the original input text that correspond to the premises but could not be fully translated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("untranslatedPremises")]
    public IReadOnlyList<GuardrailAutomatedReasoningInputTextReference>? UntranslatedPremises { get; init; }

    /// <summary>
    /// References to portions of the original input text that correspond to the claims but could not be fully translated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("untranslatedClaims")]
    public IReadOnlyList<GuardrailAutomatedReasoningInputTextReference>? UntranslatedClaims { get; init; }

    /// <summary>
    /// A confidence score between 0 and 1 indicating how certain the system is about the logical translation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("confidence")]
    public double? Confidence { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GuardrailAutomatedReasoningTranslation? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Premises.ValueEquals(other.Premises)
            && Claims.ValueEquals(other.Claims)
            && UntranslatedPremises.ValueEquals(other.UntranslatedPremises)
            && UntranslatedClaims.ValueEquals(other.UntranslatedClaims)
            && Confidence.ValueEquals(other.Confidence)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Premises);
        hash.AddValue(Claims);
        hash.AddValue(UntranslatedPremises);
        hash.AddValue(UntranslatedClaims);
        hash.AddValue(Confidence);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
