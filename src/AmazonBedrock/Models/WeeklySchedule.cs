using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record WeeklySchedule
{
    /// <summary>
    /// The day of the week on which the weekly sync runs.
    /// </summary>
    [JsonPropertyName("dayOfWeek")]
    public required DayOfWeekEnum DayOfWeek
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
