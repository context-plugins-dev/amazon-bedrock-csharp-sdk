using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record AutomatedReasoningPolicyDefinitionQualityReport
{
    /// <summary>
    /// The total number of custom types defined in the policy.
    /// </summary>
    [JsonPropertyName("typeCount")]
    public required int TypeCount { get; init; }

    /// <summary>
    /// The total number of variables defined in the policy.
    /// </summary>
    [JsonPropertyName("variableCount")]
    public required int VariableCount { get; init; }

    /// <summary>
    /// The total number of rules defined in the policy.
    /// </summary>
    [JsonPropertyName("ruleCount")]
    public required int RuleCount { get; init; }

    /// <summary>
    /// A list of custom types that are defined but not referenced by any variables or rules, suggesting they may be unnecessary.
    /// </summary>
    [JsonPropertyName("unusedTypes")]
    public required IReadOnlyList<string> UnusedTypes
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of type values that are defined but never used in any rules, indicating potential cleanup opportunities.
    /// </summary>
    [JsonPropertyName("unusedTypeValues")]
    public required IReadOnlyList<AutomatedReasoningPolicyDefinitionTypeValuePair> UnusedTypeValues
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of variables that are defined but not referenced by any rules, suggesting they may be unnecessary.
    /// </summary>
    [JsonPropertyName("unusedVariables")]
    public required IReadOnlyList<string> UnusedVariables
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of rules that may conflict with each other, potentially leading to inconsistent policy behavior.
    /// </summary>
    [JsonPropertyName("conflictingRules")]
    public required IReadOnlyList<string> ConflictingRules
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Groups of rules that operate on completely separate sets of variables, indicating the policy may be addressing multiple unrelated concerns.
    /// </summary>
    [JsonPropertyName("disjointRuleSets")]
    public required IReadOnlyList<AutomatedReasoningPolicyDisjointRuleSet> DisjointRuleSets
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AutomatedReasoningPolicyDefinitionQualityReport? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TypeCount.ValueEquals(other.TypeCount)
            && VariableCount.ValueEquals(other.VariableCount)
            && RuleCount.ValueEquals(other.RuleCount)
            && UnusedTypes.ValueEquals(other.UnusedTypes)
            && UnusedTypeValues.ValueEquals(other.UnusedTypeValues)
            && UnusedVariables.ValueEquals(other.UnusedVariables)
            && ConflictingRules.ValueEquals(other.ConflictingRules)
            && DisjointRuleSets.ValueEquals(other.DisjointRuleSets)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TypeCount);
        hash.AddValue(VariableCount);
        hash.AddValue(RuleCount);
        hash.AddValue(UnusedTypes);
        hash.AddValue(UnusedTypeValues);
        hash.AddValue(UnusedVariables);
        hash.AddValue(ConflictingRules);
        hash.AddValue(DisjointRuleSets);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
