using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ProjectType>))]
public sealed class ProjectType : OpenStringEnum<ProjectType>
{
    private ProjectType(string value) : base(value)
    {
    }

    public static readonly ProjectType Async = new("ASYNC");

    public static readonly ProjectType Sync = new("SYNC");

    public TResult Match<TResult>(Func<TResult> onAsync, Func<TResult> onSync, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Async => onAsync(),
            _ when this == Sync => onSync(),
            _ => otherwise(Value)
        };

    public void Match(Action onAsync, Action onSync, Action<string> otherwise)
    {
        if (this == Async) onAsync();
        else if (this == Sync) onSync();
        else otherwise(Value);
    }
}
