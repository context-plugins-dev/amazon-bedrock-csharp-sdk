using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The protocol used to connect to the resource.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Protocol>))]
public sealed class Protocol : OpenStringEnum<Protocol>
{
    private Protocol(string value) : base(value)
    {
    }

    public static readonly Protocol Http = new("HTTP");

    public static readonly Protocol Https = new("HTTPS");

    public TResult Match<TResult>(Func<TResult> onHttp, Func<TResult> onHttps, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Http => onHttp(),
            _ when this == Https => onHttps(),
            _ => otherwise(Value)
        };

    public void Match(Action onHttp, Action onHttps, Action<string> otherwise)
    {
        if (this == Http) onHttp();
        else if (this == Https) onHttps();
        else otherwise(Value);
    }
}
