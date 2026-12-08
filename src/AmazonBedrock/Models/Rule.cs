using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record Rule
{
    [JsonPropertyName("samplingConfig")]
    public required SamplingConfig SamplingConfig
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The list of filters that determine which agent traces should be included in the evaluation based on trace properties.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("filters")]
    public IReadOnlyList<Filter>? Filters { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sessionConfig")]
    public SessionConfig? SessionConfig { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Rule? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SamplingConfig.ValueEquals(other.SamplingConfig)
            && Filters.ValueEquals(other.Filters)
            && SessionConfig.ValueEquals(other.SessionConfig)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SamplingConfig);
        hash.AddValue(Filters);
        hash.AddValue(SessionConfig);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
