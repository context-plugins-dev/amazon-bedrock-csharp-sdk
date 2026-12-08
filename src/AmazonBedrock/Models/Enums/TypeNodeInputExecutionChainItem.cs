using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The type of execution chain item. Supported values are Iterator and Loop.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeNodeInputExecutionChainItem>))]
public sealed class TypeNodeInputExecutionChainItem : OpenStringEnum<TypeNodeInputExecutionChainItem>
{
    private TypeNodeInputExecutionChainItem(string value) : base(value)
    {
    }

    public static readonly TypeNodeInputExecutionChainItem Iterator = new("Iterator");

    public static readonly TypeNodeInputExecutionChainItem Loop = new("Loop");

    public TResult Match<TResult>(Func<TResult> onIterator, Func<TResult> onLoop, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Iterator => onIterator(),
            _ when this == Loop => onLoop(),
            _ => otherwise(Value)
        };

    public void Match(Action onIterator, Action onLoop, Action<string> otherwise)
    {
        if (this == Iterator) onIterator();
        else if (this == Loop) onLoop();
        else otherwise(Value);
    }
}
