using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// Controls long-term memory extraction for this event. When set to SKIP, the event is stored in short-term memory but is excluded from long-term memory extraction. If not specified, the event is processed for extraction as usual.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ExtractionMode>))]
public sealed class ExtractionMode : OpenStringEnum<ExtractionMode>
{
    private ExtractionMode(string value) : base(value)
    {
    }

    public static readonly ExtractionMode Skip = new("SKIP");

    public TResult Match<TResult>(Func<TResult> onSkip, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Skip => onSkip(),
            _ => otherwise(Value)
        };

    public void Match(Action onSkip, Action<string> otherwise)
    {
        if (this == Skip) onSkip();
        else otherwise(Value);
    }
}
