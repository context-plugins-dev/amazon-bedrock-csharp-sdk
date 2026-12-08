using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record AutomatedReasoningLogicStatement
{
    /// <summary>
    /// The formal logic representation of the statement using mathematical notation and logical operators.
    /// </summary>
    [JsonPropertyName("logic")]
    public required string Logic
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The natural language representation of the logical statement, providing a human-readable interpretation of the formal logic.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("naturalLanguage")]
    public string? NaturalLanguage { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
