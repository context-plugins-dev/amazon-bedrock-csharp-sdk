using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// Publish synchronization state. Only authoritative when status is ACTIVE.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DraftStatus>))]
public sealed class DraftStatus : OpenStringEnum<DraftStatus>
{
    private DraftStatus(string value) : base(value)
    {
    }

    public static readonly DraftStatus Modified = new("MODIFIED");

    public static readonly DraftStatus Unmodified = new("UNMODIFIED");

    public TResult Match<TResult>(Func<TResult> onModified,
        Func<TResult> onUnmodified,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Modified => onModified(),
            _ when this == Unmodified => onUnmodified(),
            _ => otherwise(Value)
        };

    public void Match(Action onModified, Action onUnmodified, Action<string> otherwise)
    {
        if (this == Modified) onModified();
        else if (this == Unmodified) onUnmodified();
        else otherwise(Value);
    }
}
