using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<BlueprintStage>))]
public sealed class BlueprintStage : OpenStringEnum<BlueprintStage>
{
    private BlueprintStage(string value) : base(value)
    {
    }

    public static readonly BlueprintStage Development = new("DEVELOPMENT");

    public static readonly BlueprintStage Live = new("LIVE");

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
