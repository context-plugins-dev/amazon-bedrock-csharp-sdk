using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The updated synchronization type value.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OptionalValue>))]
public sealed class OptionalValue : OpenStringEnum<OptionalValue>
{
    private OptionalValue(string value) : base(value)
    {
    }

    public static readonly OptionalValue Url = new("URL");

    public TResult Match<TResult>(Func<TResult> onUrl, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Url => onUrl(),
            _ => otherwise(Value)
        };

    public void Match(Action onUrl, Action<string> otherwise)
    {
        if (this == Url) onUrl();
        else otherwise(Value);
    }
}
