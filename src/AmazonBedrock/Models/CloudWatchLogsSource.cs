using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record CloudWatchLogsSource
{
    /// <summary>
    /// The list of agent service names to filter traces within the specified log groups.
    /// </summary>
    [JsonPropertyName("serviceNames")]
    public required IReadOnlyList<string> ServiceNames
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The list of CloudWatch log group names to read agent traces from. Maximum of 10 log groups.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("logGroupNames")]
    public IReadOnlyList<string>? LogGroupNames { get; init; }

    /// <summary>
    /// The list of CloudWatch log group name prefixes to read agent traces from. Specify this instead of logGroupNames to match log groups by prefix. Maximum of 5 prefixes. Specify either logGroupNames or logGroupNamePrefixes, not both. One of the two is required.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("logGroupNamePrefixes")]
    public IReadOnlyList<string>? LogGroupNamePrefixes { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("filterConfig")]
    public CloudWatchFilterConfig? FilterConfig { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CloudWatchLogsSource? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ServiceNames.ValueEquals(other.ServiceNames)
            && LogGroupNames.ValueEquals(other.LogGroupNames)
            && LogGroupNamePrefixes.ValueEquals(other.LogGroupNamePrefixes)
            && FilterConfig.ValueEquals(other.FilterConfig)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ServiceNames);
        hash.AddValue(LogGroupNames);
        hash.AddValue(LogGroupNamePrefixes);
        hash.AddValue(FilterConfig);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
