using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record CloudWatchLogsTraceConfig
{
    /// <summary>
    /// The list of CloudWatch log group ARNs to read agent traces from.
    /// </summary>
    [JsonPropertyName("logGroupArns")]
    public required IReadOnlyList<string> LogGroupArns
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The list of service names to filter traces within the specified log groups.
    /// </summary>
    [JsonPropertyName("serviceNames")]
    public required IReadOnlyList<string> ServiceNames
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The start time of the time range to read traces from.
    /// </summary>
    [JsonPropertyName("startTime")]
    public required string StartTime
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The end time of the time range to read traces from.
    /// </summary>
    [JsonPropertyName("endTime")]
    public required string EndTime
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rule")]
    public CloudWatchLogsRule? Rule { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CloudWatchLogsTraceConfig? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return LogGroupArns.ValueEquals(other.LogGroupArns)
            && ServiceNames.ValueEquals(other.ServiceNames)
            && StartTime.ValueEquals(other.StartTime)
            && EndTime.ValueEquals(other.EndTime)
            && Rule.ValueEquals(other.Rule)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(LogGroupArns);
        hash.AddValue(ServiceNames);
        hash.AddValue(StartTime);
        hash.AddValue(EndTime);
        hash.AddValue(Rule);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
