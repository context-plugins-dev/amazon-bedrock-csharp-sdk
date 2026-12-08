using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The node type of the incompatible node in the DoWhile loop. Some node types, like a condition node, aren't allowed in a DoWhile loop.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<IncompatibleNodeType>))]
public sealed class IncompatibleNodeType : OpenStringEnum<IncompatibleNodeType>
{
    private IncompatibleNodeType(string value) : base(value)
    {
    }

    public static readonly IncompatibleNodeType Input = new("Input");

    public static readonly IncompatibleNodeType Condition = new("Condition");

    public static readonly IncompatibleNodeType Iterator = new("Iterator");

    public static readonly IncompatibleNodeType Collector = new("Collector");

    public TResult Match<TResult>(Func<TResult> onInput,
        Func<TResult> onCondition,
        Func<TResult> onIterator,
        Func<TResult> onCollector,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Input => onInput(),
            _ when this == Condition => onCondition(),
            _ when this == Iterator => onIterator(),
            _ when this == Collector => onCollector(),
            _ => otherwise(Value)
        };

    public void Match(Action onInput,
        Action onCondition,
        Action onIterator,
        Action onCollector,
        Action<string> otherwise)
    {
        if (this == Input) onInput();
        else if (this == Condition) onCondition();
        else if (this == Iterator) onIterator();
        else if (this == Collector) onCollector();
        else otherwise(Value);
    }
}
