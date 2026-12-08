using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record GuardrailAutomatedReasoningValidFinding
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("translation")]
    public GuardrailAutomatedReasoningTranslation? Translation { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("claimsTrueScenario")]
    public GuardrailAutomatedReasoningScenario? ClaimsTrueScenario { get; init; }

    /// <summary>
    /// The automated reasoning policy rules that support why this result is considered valid.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("supportingRules")]
    public IReadOnlyList<GuardrailAutomatedReasoningRule>? SupportingRules { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("logicWarning")]
    public GuardrailAutomatedReasoningLogicWarning? LogicWarning { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GuardrailAutomatedReasoningValidFinding? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Translation.ValueEquals(other.Translation)
            && ClaimsTrueScenario.ValueEquals(other.ClaimsTrueScenario)
            && SupportingRules.ValueEquals(other.SupportingRules)
            && LogicWarning.ValueEquals(other.LogicWarning)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Translation);
        hash.AddValue(ClaimsTrueScenario);
        hash.AddValue(SupportingRules);
        hash.AddValue(LogicWarning);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
