using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record AutomatedReasoningPolicyScenario
{
    /// <summary>
    /// The logical expression or condition that defines this test scenario.
    /// </summary>
    [JsonPropertyName("expression")]
    public required string Expression
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An alternative way to express the same test scenario, used for validation and comparison purposes.
    /// </summary>
    [JsonPropertyName("alternateExpression")]
    public required string AlternateExpression
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The expected outcome when this scenario is evaluated against the policy (e.g., PASS, FAIL, VIOLATION).
    /// </summary>
    [JsonPropertyName("expectedResult")]
    public required ExpectedResult ExpectedResult
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The list of rule identifiers that are expected to be triggered or evaluated by this test scenario.
    /// </summary>
    [JsonPropertyName("ruleIds")]
    public required IReadOnlyList<string> RuleIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AutomatedReasoningPolicyScenario? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Expression.ValueEquals(other.Expression)
            && AlternateExpression.ValueEquals(other.AlternateExpression)
            && ExpectedResult.ValueEquals(other.ExpectedResult)
            && RuleIds.ValueEquals(other.RuleIds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Expression);
        hash.AddValue(AlternateExpression);
        hash.AddValue(ExpectedResult);
        hash.AddValue(RuleIds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
