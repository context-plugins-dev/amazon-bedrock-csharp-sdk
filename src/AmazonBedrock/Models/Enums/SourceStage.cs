using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// Source stage to copy from
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SourceStage>))]
public sealed class SourceStage : OpenStringEnum<SourceStage>
{
    private SourceStage(string value) : base(value)
    {
    }

    public static readonly SourceStage Development = new("DEVELOPMENT");

    public static readonly SourceStage Live = new("LIVE");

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
