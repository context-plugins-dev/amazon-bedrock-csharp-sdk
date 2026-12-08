using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<DetectionScope>))]
public sealed class DetectionScope : OpenStringEnum<DetectionScope>
{
    private DetectionScope(string value) : base(value)
    {
    }

    public static readonly DetectionScope Standard = new("STANDARD");

    public static readonly DetectionScope Custom = new("CUSTOM");

    public TResult Match<TResult>(Func<TResult> onStandard, Func<TResult> onCustom, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Standard => onStandard(),
            _ when this == Custom => onCustom(),
            _ => otherwise(Value)
        };

    public void Match(Action onStandard, Action onCustom, Action<string> otherwise)
    {
        if (this == Standard) onStandard();
        else if (this == Custom) onCustom();
        else otherwise(Value);
    }
}
