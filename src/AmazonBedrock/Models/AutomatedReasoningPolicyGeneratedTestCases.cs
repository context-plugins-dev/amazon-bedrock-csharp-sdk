using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record AutomatedReasoningPolicyGeneratedTestCases
{
    /// <summary>
    /// Represents a collection of generated test cases.
    /// </summary>
    [JsonPropertyName("generatedTestCases")]
    public required IReadOnlyList<AutomatedReasoningPolicyGeneratedTestCase> GeneratedTestCases
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AutomatedReasoningPolicyGeneratedTestCases? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return GeneratedTestCases.ValueEquals(other.GeneratedTestCases)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(GeneratedTestCases);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
