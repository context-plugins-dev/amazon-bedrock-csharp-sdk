using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record GatewayInterceptorConfiguration
{
    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("interceptor")]
    public required InterceptorConfiguration Interceptor
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The supported points of interception. This field specifies which points during the gateway invocation to invoke the interceptor
    /// </summary>
    [JsonPropertyName("interceptionPoints")]
    public required IReadOnlyList<InterceptionPoint> InterceptionPoints
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("inputConfiguration")]
    public InterceptorInputConfiguration? InputConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GatewayInterceptorConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Interceptor.ValueEquals(other.Interceptor)
            && InterceptionPoints.ValueEquals(other.InterceptionPoints)
            && InputConfiguration.ValueEquals(other.InputConfiguration)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Interceptor);
        hash.AddValue(InterceptionPoints);
        hash.AddValue(InputConfiguration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
