using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The name of field or attribute to apply sorting of data.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AttributeEnum>))]
public sealed class AttributeEnum : OpenStringEnum<AttributeEnum>
{
    private AttributeEnum(string value) : base(value)
    {
    }

    public static readonly AttributeEnum Status = new("STATUS");

    public static readonly AttributeEnum StartedAt = new("STARTED_AT");

    public TResult Match<TResult>(Func<TResult> onStatus, Func<TResult> onStartedAt, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Status => onStatus(),
            _ when this == StartedAt => onStartedAt(),
            _ => otherwise(Value)
        };

    public void Match(Action onStatus, Action onStartedAt, Action<string> otherwise)
    {
        if (this == Status) onStatus();
        else if (this == StartedAt) onStartedAt();
        else otherwise(Value);
    }
}
