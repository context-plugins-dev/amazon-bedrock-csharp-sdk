using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The event filter condition to apply. Use this to filter sessions based on event presence.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EventFilter>))]
public sealed class EventFilter : OpenStringEnum<EventFilter>
{
    private EventFilter(string value) : base(value)
    {
    }

    public static readonly EventFilter HasEvents = new("HAS_EVENTS");

    public TResult Match<TResult>(Func<TResult> onHasEvents, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == HasEvents => onHasEvents(),
            _ => otherwise(Value)
        };

    public void Match(Action onHasEvents, Action<string> otherwise)
    {
        if (this == HasEvents) onHasEvents();
        else otherwise(Value);
    }
}
