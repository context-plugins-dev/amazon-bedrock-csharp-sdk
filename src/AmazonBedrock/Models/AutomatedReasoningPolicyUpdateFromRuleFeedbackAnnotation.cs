using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record AutomatedReasoningPolicyUpdateFromRuleFeedbackAnnotation
{
    /// <summary>
    /// The list of rule identifiers that the feedback applies to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ruleIds")]
    public IReadOnlyList<string>? RuleIds { get; init; }

    /// <summary>
    /// The feedback information about rule performance, including suggestions for improvements or corrections.
    /// </summary>
    [JsonPropertyName("feedback")]
    public required string Feedback
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AutomatedReasoningPolicyUpdateFromRuleFeedbackAnnotation? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RuleIds.ValueEquals(other.RuleIds)
            && Feedback.ValueEquals(other.Feedback)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RuleIds);
        hash.AddValue(Feedback);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
