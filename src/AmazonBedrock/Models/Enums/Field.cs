using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The field to exclude from the interceptor input.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Field>))]
public sealed class Field : OpenStringEnum<Field>
{
    private Field(string value) : base(value)
    {
    }

    public static readonly Field ResponseBody = new("RESPONSE_BODY");

    public TResult Match<TResult>(Func<TResult> onResponseBody, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ResponseBody => onResponseBody(),
            _ => otherwise(Value)
        };

    public void Match(Action onResponseBody, Action<string> otherwise)
    {
        if (this == ResponseBody) onResponseBody();
        else otherwise(Value);
    }
}
