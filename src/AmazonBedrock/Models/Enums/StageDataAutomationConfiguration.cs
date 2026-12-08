using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// Data automation stage.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StageDataAutomationConfiguration>))]
public sealed class StageDataAutomationConfiguration : OpenStringEnum<StageDataAutomationConfiguration>
{
    private StageDataAutomationConfiguration(string value) : base(value)
    {
    }

    public static readonly StageDataAutomationConfiguration Live = new("LIVE");

    public static readonly StageDataAutomationConfiguration Development = new("DEVELOPMENT");

    public TResult Match<TResult>(Func<TResult> onLive, Func<TResult> onDevelopment, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Live => onLive(),
            _ when this == Development => onDevelopment(),
            _ => otherwise(Value)
        };

    public void Match(Action onLive, Action onDevelopment, Action<string> otherwise)
    {
        if (this == Live) onLive();
        else if (this == Development) onDevelopment();
        else otherwise(Value);
    }
}
