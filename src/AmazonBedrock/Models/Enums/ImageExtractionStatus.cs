using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// Whether image extraction is enabled or disabled.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ImageExtractionStatus>))]
public sealed class ImageExtractionStatus : OpenStringEnum<ImageExtractionStatus>
{
    private ImageExtractionStatus(string value) : base(value)
    {
    }

    public static readonly ImageExtractionStatus Enabled = new("ENABLED");

    public static readonly ImageExtractionStatus Disabled = new("DISABLED");

    public TResult Match<TResult>(Func<TResult> onEnabled, Func<TResult> onDisabled, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enabled => onEnabled(),
            _ when this == Disabled => onDisabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnabled, Action onDisabled, Action<string> otherwise)
    {
        if (this == Enabled) onEnabled();
        else if (this == Disabled) onDisabled();
        else otherwise(Value);
    }
}
