using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<InterceptionPoint>))]
public sealed class InterceptionPoint : OpenStringEnum<InterceptionPoint>
{
    private InterceptionPoint(string value) : base(value)
    {
    }

    public static readonly InterceptionPoint Request = new("REQUEST");

    public static readonly InterceptionPoint Response = new("RESPONSE");

    public TResult Match<TResult>(Func<TResult> onRequest, Func<TResult> onResponse, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Request => onRequest(),
            _ when this == Response => onResponse(),
            _ => otherwise(Value)
        };

    public void Match(Action onRequest, Action onResponse, Action<string> otherwise)
    {
        if (this == Request) onRequest();
        else if (this == Response) onResponse();
        else otherwise(Value);
    }
}
