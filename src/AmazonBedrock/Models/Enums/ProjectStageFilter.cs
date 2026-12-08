using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ProjectStageFilter>))]
public sealed class ProjectStageFilter : OpenStringEnum<ProjectStageFilter>
{
    private ProjectStageFilter(string value) : base(value)
    {
    }

    public static readonly ProjectStageFilter Development = new("DEVELOPMENT");

    public static readonly ProjectStageFilter Live = new("LIVE");

    public static readonly ProjectStageFilter All = new("ALL");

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
