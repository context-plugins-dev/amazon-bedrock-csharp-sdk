using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// Whether the source node that the connection begins from is a condition node (Conditional) or not (Data).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeFlowConnection>))]
public sealed class TypeFlowConnection : OpenStringEnum<TypeFlowConnection>
{
    private TypeFlowConnection(string value) : base(value)
    {
    }

    public static readonly TypeFlowConnection Data = new("Data");

    public static readonly TypeFlowConnection Conditional = new("Conditional");

    public TResult Match<TResult>(Func<TResult> onData, Func<TResult> onConditional, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Data => onData(),
            _ when this == Conditional => onConditional(),
            _ => otherwise(Value)
        };

    public void Match(Action onData, Action onConditional, Action<string> otherwise)
    {
        if (this == Data) onData();
        else if (this == Conditional) onConditional();
        else otherwise(Value);
    }
}
