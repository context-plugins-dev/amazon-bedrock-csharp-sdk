using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record ApiGatewayToolFilter
{
    /// <summary>
    /// Resource path to match in the REST API. Supports exact paths (for example, /pets) or wildcard paths (for example, /pets/* to match all paths under /pets). Must match existing paths in the REST API.
    /// </summary>
    [JsonPropertyName("filterPath")]
    public required string FilterPath
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The methods to filter for.
    /// </summary>
    [JsonPropertyName("methods")]
    public required IReadOnlyList<MethodApiGatewayToolFilter> Methods
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ApiGatewayToolFilter? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FilterPath.ValueEquals(other.FilterPath)
            && Methods.ValueEquals(other.Methods)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FilterPath);
        hash.AddValue(Methods);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
