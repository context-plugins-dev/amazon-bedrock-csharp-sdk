using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<SortBy>))]
public sealed class SortBy : OpenStringEnum<SortBy>
{
    private SortBy(string value) : base(value)
    {
    }

    public static readonly SortBy CreationTime = new("CreationTime");

    public TResult Match<TResult>(Func<TResult> onCreationTime, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CreationTime => onCreationTime(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreationTime, Action<string> otherwise)
    {
        if (this == CreationTime) onCreationTime();
        else otherwise(Value);
    }
}
