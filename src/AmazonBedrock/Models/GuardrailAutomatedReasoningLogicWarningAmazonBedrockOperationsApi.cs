using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record GuardrailAutomatedReasoningLogicWarningAmazonBedrockOperationsApi
{
    /// <summary>
    /// The category of the detected logical issue, such as statements that are always true or always false.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("type")]
    public TypeAlwaysfalse? Type { get; init; }

    /// <summary>
    /// The logical statements that serve as premises under which the claims are validated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("premises")]
    public IReadOnlyList<GuardrailAutomatedReasoningStatement>? Premises { get; init; }

    /// <summary>
    /// The logical statements that are validated while assuming the policy and premises.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("claims")]
    public IReadOnlyList<GuardrailAutomatedReasoningStatement>? Claims { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GuardrailAutomatedReasoningLogicWarningAmazonBedrockOperationsApi? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Type.ValueEquals(other.Type)
            && Premises.ValueEquals(other.Premises)
            && Claims.ValueEquals(other.Claims)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Type);
        hash.AddValue(Premises);
        hash.AddValue(Claims);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
