using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record SatisfiedCondition
{
    /// <summary>
    /// The name of the condition that was satisfied.
    /// </summary>
    [JsonPropertyName("conditionName")]
    public required string ConditionName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
