using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// Optional field to get a specific Blueprint stage
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BlueprintStageBlueprintsRequest>))]
public sealed class BlueprintStageBlueprintsRequest : OpenStringEnum<BlueprintStageBlueprintsRequest>
{
    private BlueprintStageBlueprintsRequest(string value) : base(value)
    {
    }

    public static readonly BlueprintStageBlueprintsRequest Development = new("DEVELOPMENT");

    public static readonly BlueprintStageBlueprintsRequest Live = new("LIVE");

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
