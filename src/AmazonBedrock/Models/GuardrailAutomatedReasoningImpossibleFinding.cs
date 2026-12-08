using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record GuardrailAutomatedReasoningImpossibleFinding
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("translation")]
    public GuardrailAutomatedReasoningTranslation? Translation { get; init; }

    /// <summary>
    /// The automated reasoning policy rules that contradict the claims and/or premises in the input.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("contradictingRules")]
    public IReadOnlyList<GuardrailAutomatedReasoningRule>? ContradictingRules { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("logicWarning")]
    public GuardrailAutomatedReasoningLogicWarning? LogicWarning { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GuardrailAutomatedReasoningImpossibleFinding? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Translation.ValueEquals(other.Translation)
            && ContradictingRules.ValueEquals(other.ContradictingRules)
            && LogicWarning.ValueEquals(other.LogicWarning)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Translation);
        hash.AddValue(ContradictingRules);
        hash.AddValue(LogicWarning);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
