using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record CloudWatchLogsInputConfig
{
    /// <summary>
    /// The list of CloudWatch log group names to monitor for agent traces.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("logGroupNames")]
    public IReadOnlyList<string>? LogGroupNames { get; init; }

    /// <summary>
    /// The list of CloudWatch log group name prefixes to monitor for agent traces. Specify this instead of logGroupNames to match log groups by prefix. Specify either logGroupNames or logGroupNamePrefixes, not both. One of the two is required.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("logGroupNamePrefixes")]
    public IReadOnlyList<string>? LogGroupNamePrefixes { get; init; }

    /// <summary>
    /// The list of service names to filter traces within the specified log groups. Used to identify relevant agent sessions.
    /// </summary>
    [JsonPropertyName("serviceNames")]
    public required IReadOnlyList<string> ServiceNames
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CloudWatchLogsInputConfig? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return LogGroupNames.ValueEquals(other.LogGroupNames)
            && LogGroupNamePrefixes.ValueEquals(other.LogGroupNamePrefixes)
            && ServiceNames.ValueEquals(other.ServiceNames)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(LogGroupNames);
        hash.AddValue(LogGroupNamePrefixes);
        hash.AddValue(ServiceNames);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
