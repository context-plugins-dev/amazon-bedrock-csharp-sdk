using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// Controls precedence when a client request supplies a query parameter whose name matches a configured static query parameter. If not set, defaults to CLIENT_OVERRIDE: CLIENT_OVERRIDE - The client-supplied value overrides the configured static value for that parameter name. STATIC_OVERRIDE - The configured static value is retained, overriding the client-supplied value for that parameter name.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StaticQueryParameterConflictResolution>))]
public sealed class StaticQueryParameterConflictResolution : OpenStringEnum<StaticQueryParameterConflictResolution>
{
    private StaticQueryParameterConflictResolution(string value) : base(value)
    {
    }

    public static readonly StaticQueryParameterConflictResolution ClientOverride = new("CLIENT_OVERRIDE");

    public static readonly StaticQueryParameterConflictResolution StaticOverride = new("STATIC_OVERRIDE");

    public TResult Match<TResult>(Func<TResult> onClientOverride,
        Func<TResult> onStaticOverride,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ClientOverride => onClientOverride(),
            _ when this == StaticOverride => onStaticOverride(),
            _ => otherwise(Value)
        };

    public void Match(Action onClientOverride, Action onStaticOverride, Action<string> otherwise)
    {
        if (this == ClientOverride) onClientOverride();
        else if (this == StaticOverride) onStaticOverride();
        else otherwise(Value);
    }
}
