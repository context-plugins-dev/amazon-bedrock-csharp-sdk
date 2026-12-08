using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<BlueprintStageFilter>))]
public sealed class BlueprintStageFilter : OpenStringEnum<BlueprintStageFilter>
{
    private BlueprintStageFilter(string value) : base(value)
    {
    }

    public static readonly BlueprintStageFilter Development = new("DEVELOPMENT");

    public static readonly BlueprintStageFilter Live = new("LIVE");

    public static readonly BlueprintStageFilter All = new("ALL");

    public TResult Match<TResult>(Func<TResult> onDevelopment,
        Func<TResult> onLive,
        Func<TResult> onAll,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Development => onDevelopment(),
            _ when this == Live => onLive(),
            _ when this == All => onAll(),
            _ => otherwise(Value)
        };

    public void Match(Action onDevelopment, Action onLive, Action onAll, Action<string> otherwise)
    {
        if (this == Development) onDevelopment();
        else if (this == Live) onLive();
        else if (this == All) onAll();
        else otherwise(Value);
    }
}
