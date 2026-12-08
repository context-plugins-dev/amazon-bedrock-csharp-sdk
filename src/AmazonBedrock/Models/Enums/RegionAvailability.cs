using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// Region availability.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RegionAvailability>))]
public sealed class RegionAvailability : OpenStringEnum<RegionAvailability>
{
    private RegionAvailability(string value) : base(value)
    {
    }

    public static readonly RegionAvailability Available = new("AVAILABLE");

    public static readonly RegionAvailability NotAvailable = new("NOT_AVAILABLE");

    public TResult Match<TResult>(Func<TResult> onAvailable,
        Func<TResult> onNotAvailable,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Available => onAvailable(),
            _ when this == NotAvailable => onNotAvailable(),
            _ => otherwise(Value)
        };

    public void Match(Action onAvailable, Action onNotAvailable, Action<string> otherwise)
    {
        if (this == Available) onAvailable();
        else if (this == NotAvailable) onNotAvailable();
        else otherwise(Value);
    }
}
