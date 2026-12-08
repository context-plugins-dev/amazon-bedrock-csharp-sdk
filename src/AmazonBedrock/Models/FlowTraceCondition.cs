using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record FlowTraceCondition
{
    /// <summary>
    /// The name of the condition.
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
