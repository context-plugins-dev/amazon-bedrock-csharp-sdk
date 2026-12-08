using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record AutomatedReasoningPolicyAddRuleFromNaturalLanguageAnnotation
{
    /// <summary>
    /// The natural language description of the rule that should be converted into a formal logical expression.
    /// </summary>
    [JsonPropertyName("naturalLanguage")]
    public required string NaturalLanguage
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
