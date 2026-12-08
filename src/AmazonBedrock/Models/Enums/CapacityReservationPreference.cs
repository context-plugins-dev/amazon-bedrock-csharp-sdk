using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The Capacity Reservation preference for the instances.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CapacityReservationPreference>))]
public sealed class CapacityReservationPreference : OpenStringEnum<CapacityReservationPreference>
{
    private CapacityReservationPreference(string value) : base(value)
    {
    }

    public static readonly CapacityReservationPreference CapacityReservationsOnly = new("capacity-reservations-only");

    public static readonly CapacityReservationPreference Open = new("open");

    public static readonly CapacityReservationPreference None = new("none");

    public TResult Match<TResult>(Func<TResult> onCapacityReservationsOnly,
        Func<TResult> onOpen,
        Func<TResult> onNone,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CapacityReservationsOnly => onCapacityReservationsOnly(),
            _ when this == Open => onOpen(),
            _ when this == None => onNone(),
            _ => otherwise(Value)
        };

    public void Match(Action onCapacityReservationsOnly, Action onOpen, Action onNone, Action<string> otherwise)
    {
        if (this == CapacityReservationsOnly) onCapacityReservationsOnly();
        else if (this == Open) onOpen();
        else if (this == None) onNone();
        else otherwise(Value);
    }
}
