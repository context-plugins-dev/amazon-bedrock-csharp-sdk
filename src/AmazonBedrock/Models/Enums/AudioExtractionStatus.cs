using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// Whether audio extraction is enabled or disabled.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AudioExtractionStatus>))]
public sealed class AudioExtractionStatus : OpenStringEnum<AudioExtractionStatus>
{
    private AudioExtractionStatus(string value) : base(value)
    {
    }

    public static readonly AudioExtractionStatus Enabled = new("ENABLED");

    public static readonly AudioExtractionStatus Disabled = new("DISABLED");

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
