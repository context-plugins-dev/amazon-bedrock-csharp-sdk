using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// Whether video extraction is enabled or disabled.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<VideoExtractionStatus>))]
public sealed class VideoExtractionStatus : OpenStringEnum<VideoExtractionStatus>
{
    private VideoExtractionStatus(string value) : base(value)
    {
    }

    public static readonly VideoExtractionStatus Enabled = new("ENABLED");

    public static readonly VideoExtractionStatus Disabled = new("DISABLED");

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
