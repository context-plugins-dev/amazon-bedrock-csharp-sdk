using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The monitoring level for the instances.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Monitoring>))]
public sealed class Monitoring : OpenStringEnum<Monitoring>
{
    private Monitoring(string value) : base(value)
    {
    }

    public static readonly Monitoring Basic = new("BASIC");

    public static readonly Monitoring Detailed = new("DETAILED");

    public TResult Match<TResult>(Func<TResult> onBasic, Func<TResult> onDetailed, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Basic => onBasic(),
            _ when this == Detailed => onDetailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onBasic, Action onDetailed, Action<string> otherwise)
    {
        if (this == Basic) onBasic();
        else if (this == Detailed) onDetailed();
        else otherwise(Value);
    }
}
