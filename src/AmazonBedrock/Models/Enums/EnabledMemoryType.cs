using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<EnabledMemoryType>))]
public sealed class EnabledMemoryType : OpenStringEnum<EnabledMemoryType>
{
    private EnabledMemoryType(string value) : base(value)
    {
    }

    public static readonly EnabledMemoryType SessionSummary = new("SESSION_SUMMARY");

    public TResult Match<TResult>(Func<TResult> onSessionSummary, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SessionSummary => onSessionSummary(),
            _ => otherwise(Value)
        };

    public void Match(Action onSessionSummary, Action<string> otherwise)
    {
        if (this == SessionSummary) onSessionSummary();
        else otherwise(Value);
    }
}
