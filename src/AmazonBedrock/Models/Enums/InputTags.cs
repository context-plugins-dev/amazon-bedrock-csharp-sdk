using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// Whether to honor or ignore input tags at runtime.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<InputTags>))]
public sealed class InputTags : OpenStringEnum<InputTags>
{
    private InputTags(string value) : base(value)
    {
    }

    public static readonly InputTags Honor = new("HONOR");

    public static readonly InputTags Ignore = new("IGNORE");

    public TResult Match<TResult>(Func<TResult> onHonor, Func<TResult> onIgnore, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Honor => onHonor(),
            _ when this == Ignore => onIgnore(),
            _ => otherwise(Value)
        };

    public void Match(Action onHonor, Action onIgnore, Action<string> otherwise)
    {
        if (this == Honor) onHonor();
        else if (this == Ignore) onIgnore();
        else otherwise(Value);
    }
}
