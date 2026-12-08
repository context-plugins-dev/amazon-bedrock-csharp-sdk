using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The data deletion policy for the data source.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DataDeletionPolicy>))]
public sealed class DataDeletionPolicy : OpenStringEnum<DataDeletionPolicy>
{
    private DataDeletionPolicy(string value) : base(value)
    {
    }

    public static readonly DataDeletionPolicy Retain = new("RETAIN");

    public static readonly DataDeletionPolicy Delete = new("DELETE");

    public TResult Match<TResult>(Func<TResult> onRetain, Func<TResult> onDelete, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Retain => onRetain(),
            _ when this == Delete => onDelete(),
            _ => otherwise(Value)
        };

    public void Match(Action onRetain, Action onDelete, Action<string> otherwise)
    {
        if (this == Retain) onRetain();
        else if (this == Delete) onDelete();
        else otherwise(Value);
    }
}
