using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// Target stage to copy to
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TargetStage>))]
public sealed class TargetStage : OpenStringEnum<TargetStage>
{
    private TargetStage(string value) : base(value)
    {
    }

    public static readonly TargetStage Development = new("DEVELOPMENT");

    public static readonly TargetStage Live = new("LIVE");

    public TResult Match<TResult>(Func<TResult> onDevelopment, Func<TResult> onLive, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Development => onDevelopment(),
            _ when this == Live => onLive(),
            _ => otherwise(Value)
        };

    public void Match(Action onDevelopment, Action onLive, Action<string> otherwise)
    {
        if (this == Development) onDevelopment();
        else if (this == Live) onLive();
        else otherwise(Value);
    }
}
