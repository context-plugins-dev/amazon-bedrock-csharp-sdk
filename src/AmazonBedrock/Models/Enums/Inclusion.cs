using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// Specifies whether to include or exclude the table during query generation. If you specify EXCLUDE, the table will be ignored. If you specify INCLUDE, all other tables will be ignored.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Inclusion>))]
public sealed class Inclusion : OpenStringEnum<Inclusion>
{
    private Inclusion(string value) : base(value)
    {
    }

    public static readonly Inclusion Include = new("INCLUDE");

    public static readonly Inclusion Exclude = new("EXCLUDE");

    public TResult Match<TResult>(Func<TResult> onInclude, Func<TResult> onExclude, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Include => onInclude(),
            _ when this == Exclude => onExclude(),
            _ => otherwise(Value)
        };

    public void Match(Action onInclude, Action onExclude, Action<string> otherwise)
    {
        if (this == Include) onInclude();
        else if (this == Exclude) onExclude();
        else otherwise(Value);
    }
}
