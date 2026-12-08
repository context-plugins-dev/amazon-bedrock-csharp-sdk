using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record AutomatedReasoningPolicyDisjointRuleSet
{
    /// <summary>
    /// The set of variables that are used by the rules in this disjoint set.
    /// </summary>
    [JsonPropertyName("variables")]
    public required IReadOnlyList<string> Variables
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The list of rules that form this disjoint set, all operating on the same set of variables.
    /// </summary>
    [JsonPropertyName("rules")]
    public required IReadOnlyList<string> Rules
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AutomatedReasoningPolicyDisjointRuleSet? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Variables.ValueEquals(other.Variables)
            && Rules.ValueEquals(other.Rules)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Variables);
        hash.AddValue(Rules);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
