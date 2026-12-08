using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The type of synchronization used for this record.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SynchronizationType>))]
public sealed class SynchronizationType : OpenStringEnum<SynchronizationType>
{
    private SynchronizationType(string value) : base(value)
    {
    }

    public static readonly SynchronizationType Url = new("URL");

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
