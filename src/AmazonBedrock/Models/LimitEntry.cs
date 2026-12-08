using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record LimitEntry
{
    /// <summary>
    /// A map of dimension names to dimension values for this rule entry. Keys must match the parent rate limit's dimension keys. Values may use * as a wildcard, but only in trailing positions based on the dimension keys ordering.
    /// </summary>
    [JsonPropertyName("dimensions")]
    public required IReadOnlyDictionary<string, string> Dimensions
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    /// <summary>
    /// The request rate limit configuration. Specifies the maximum number of requests allowed per time period.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("requests")]
    public IReadOnlyList<RateConfig>? Requests { get; init; }

    /// <summary>
    /// The token rate limit configuration. Specifies the maximum number of tokens allowed per time period.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tokens")]
    public IReadOnlyList<RateConfig>? Tokens { get; init; }

    /// <summary>
    /// The connection rate limit configuration. Specifies the maximum number of concurrent connections allowed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("connections")]
    public IReadOnlyList<RateConfig>? Connections { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(LimitEntry? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Dimensions.ValueEquals(other.Dimensions)
            && Requests.ValueEquals(other.Requests)
            && Tokens.ValueEquals(other.Tokens)
            && Connections.ValueEquals(other.Connections)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Dimensions);
        hash.AddValue(Requests);
        hash.AddValue(Tokens);
        hash.AddValue(Connections);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
