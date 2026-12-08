using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record AutomatedReasoningPolicyUpdateFromScenarioFeedbackAnnotation
{
    /// <summary>
    /// The list of rule identifiers that were involved in the scenario being evaluated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ruleIds")]
    public IReadOnlyList<string>? RuleIds { get; init; }

    /// <summary>
    /// The logical expression that defines the test scenario that generated this feedback.
    /// </summary>
    [JsonPropertyName("scenarioExpression")]
    public required string ScenarioExpression
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The feedback information about scenario performance, including any issues or improvements identified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("feedback")]
    public string? Feedback { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AutomatedReasoningPolicyUpdateFromScenarioFeedbackAnnotation? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RuleIds.ValueEquals(other.RuleIds)
            && ScenarioExpression.ValueEquals(other.ScenarioExpression)
            && Feedback.ValueEquals(other.Feedback)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RuleIds);
        hash.AddValue(ScenarioExpression);
        hash.AddValue(Feedback);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
