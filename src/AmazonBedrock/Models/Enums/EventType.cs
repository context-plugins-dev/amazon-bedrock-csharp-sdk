using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<EventType>))]
public sealed class EventType : OpenStringEnum<EventType>
{
    private EventType(string value) : base(value)
    {
    }

    public static readonly EventType Node = new("Node");

    public static readonly EventType Flow = new("Flow");

    public TResult Match<TResult>(Func<TResult> onNode, Func<TResult> onFlow, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Node => onNode(),
            _ when this == Flow => onFlow(),
            _ => otherwise(Value)
        };

    public void Match(Action onNode, Action onFlow, Action<string> otherwise)
    {
        if (this == Node) onNode();
        else if (this == Flow) onFlow();
        else otherwise(Value);
    }
}
