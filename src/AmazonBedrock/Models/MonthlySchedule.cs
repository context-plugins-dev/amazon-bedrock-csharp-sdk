using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record MonthlySchedule
{
    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("dayOfMonth")]
    public required DayOfMonth DayOfMonth
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
